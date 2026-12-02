
using System.Collections.Generic;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class ScenaNoapte : Scene
{
    private Material _nightMaterial = null!;

    // Cele patru felinare.
    private readonly Vector3[] _lampPositions =
 {
    new(-3.2f, 3.8f, -5.5f),
    new( 3.2f, 3.8f, -5.5f),
    new(-3.2f, 3.8f,  5.5f),
    new( 3.2f, 3.8f,  5.5f)
};

    private readonly float[] _lampPowers = { 1, 1, 1, 1 };
    private readonly Tween[] _lampTweens = new Tween[4];

    private bool _lampsOn = true;
    private bool _sequenceActive;
    private float _sequenceElapsed;

    private const float LampAnimationDuration = 1.0f;
    private const float LampDelay = 0.35f;

    // Obiectele vizibile ale felinarelor.
    private readonly SceneObject[] _bulbs = new SceneObject[4];

    // Direcția luminii lunii.
    private readonly Vector3 _moonDirection =
        Vector3.Normalize(new Vector3(0.4f, -1.0f, 0.25f));

    public override string Name => "Scena de noapte";

    public new Vector3 CameraPosition =>
    new(9.0f, 7.0f, 12.0f);

    public new Vector3 CameraTarget =>
        new(0.0f, 0.8f, 0.0f);

    public override string Status =>
        $"Luna: activa | Felinare: {(_lampsOn ? "aprinse" : "stinse")} | Lanterna: activa";

    public override IEnumerable<string> ActionNames =>
        new[] { "L - aprinde/stinge felinarele" };


    protected override void Load(Input input)
    {
        input.Bind("toggle-lamps", Keys.L);

        _nightMaterial = AddMaterial(
            "night",
            "night.vert",
            "night.frag"
        );

        _nightMaterial
            .Param("uKs", 0.0f, 1.0f, 0.35f)
            .Param("uShininess", 2.0f, 32.0f, 12.0f);

        // TERENUL
        var ground = AddObject("Teren", Shapes.Cube(), _nightMaterial);
        ground.Transform.Position = new Vector3(0, -0.25f, 0);
        ground.Transform.Scale = new Vector3(15, 0.5f, 17);
        ground.Tint = new Color4(0.12f, 0.15f, 0.22f, 1);

        // ASFALTUL
        var road = AddObject("Asfalt", Shapes.Cube(), _nightMaterial);
        road.Transform.Position = new Vector3(0, 0.025f, 0);
        road.Transform.Scale = new Vector3(6.2f, 0.12f, 17);
        road.Tint = new Color4(0.12f, 0.13f, 0.16f, 1);

        // TROTUARE
        for (int side = -1; side <= 1; side += 2)
        {
            var sidewalk = AddObject(
                "Trotuar",
                Shapes.Cube(),
                _nightMaterial
            );

            sidewalk.Transform.Position =
                new Vector3(side * 3.65f, 0.12f, 0);

            sidewalk.Transform.Scale =
                new Vector3(1.0f, 0.25f, 17);

            sidewalk.Tint = new Color4(0.32f, 0.33f, 0.38f, 1);

            // Bordura
            var curb = AddObject(
                "Bordura",
                Shapes.Cube(),
                _nightMaterial
            );

            curb.Transform.Position =
                new Vector3(side * 3.12f, 0.12f, 0);

            curb.Transform.Scale =
                new Vector3(0.12f, 0.25f, 17);

            curb.Tint = new Color4(0.55f, 0.56f, 0.60f, 1);
        }

        // MARCAJE RUTIERE
        for (int i = -7; i <= 7; i += 2)
        {
            var marking = AddObject(
                "Marcaj rutier",
                Shapes.Cube(),
                Basic
            );

            marking.Transform.Position =
                new Vector3(0, 0.095f, i);

            marking.Transform.Scale =
                new Vector3(0.12f, 0.015f, 0.9f);

            marking.Tint = new Color4(0.9f, 0.85f, 0.65f, 1);
        }

        // CLADIRI PE AMBELE PARTI ALE STRAZII
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = -1; i <= 1; i++)
            {
                float height = 2.5f + (i == 0 ? 0.8f : 0.0f);
                float z = i * 5.0f;

                var building = AddObject(
                    "Cladire",
                    Shapes.Cube(),
                    _nightMaterial
                );

                building.Transform.Position =
                    new Vector3(side * 5.8f, height / 2.0f, z);

                building.Transform.Scale =
                    new Vector3(3.0f, height, 4.0f);

                building.Tint = new Color4(
                    0.20f + (i + 1) * 0.025f,
                    0.23f,
                    0.34f,
                    1
                );

                // Acoperisul cladirii
                var roof = AddObject(
                    "Acoperis",
                    Shapes.Cube(),
                    _nightMaterial
                );

                roof.Transform.Position =
                    new Vector3(side * 5.8f, height + 0.12f, z);

                roof.Transform.Scale =
                    new Vector3(3.2f, 0.25f, 4.2f);

                roof.Tint = new Color4(0.12f, 0.13f, 0.21f, 1);

                // Ferestre luminoase pe fatada orientata spre strada.
                for (int floor = 0; floor < 2; floor++)
                {
                    for (int window = -1; window <= 1; window++)
                    {
                        var windowObject = AddObject(
                            "Fereastra",
                            Shapes.Cube(),
                            Basic
                        );

                        windowObject.Transform.Position =
                            new Vector3(
                                side * 4.275f,
                                0.9f + floor * 1.0f,
                                z + window * 1.0f
                            );

                        windowObject.Transform.Scale =
                            new Vector3(0.035f, 0.45f, 0.48f);

                        windowObject.Tint =
                            new Color4(1.0f, 0.72f, 0.30f, 1);
                    }
                }
            }
        }


        // DEALUL DIN FUNDAL
        var hill = AddObject(
            "Deal",
            Shapes.Sphere(1.0f, 32, 20),
            _nightMaterial
        );

        hill.Transform.Position = new Vector3(0, 0.0f, -15.0f);
        hill.Transform.Scale = new Vector3(12.0f, 3.5f, 5.0f);
        hill.Tint = new Color4(0.09f, 0.17f, 0.16f, 1);

        // VEGETATIE PE DEAL
        for (int i = 0; i < 9; i++)
        {
            float x = -8.0f + i * 2.0f;
            float z = -17.0f - (i % 3) * 0.8f;

            // Trunchiul.
            var trunk = AddObject(
                "Trunchi copac",
                Shapes.Cube(),
                _nightMaterial
            );

            trunk.Transform.Position =
                new Vector3(x, 1.0f, z);

            trunk.Transform.Scale =
                new Vector3(0.20f, 1.0f, 0.20f);

            trunk.Tint = new Color4(0.18f, 0.12f, 0.10f, 1);

            // Coroana.
            var leaves = AddObject(
                "Coroana copac",
                Shapes.Sphere(1.0f, 16, 12),
                _nightMaterial
            );

            leaves.Transform.Position =
                new Vector3(x, 2.2f, z);

            leaves.Transform.Scale =
                new Vector3(0.9f, 1.2f, 0.9f);

            leaves.Tint = new Color4(0.07f, 0.19f, 0.13f, 1);
        }



        // FELINARE MODERNE CU LED
        for (int i = 0; i < 4; i++)
        {
            float side = _lampPositions[i].X < 0 ? -1.0f : 1.0f;
            float z = _lampPositions[i].Z;

            // Stalp metalic subtire.
            var pole = AddObject(
                "Stalp LED",
                Shapes.Cube(),
                _nightMaterial
            );

            pole.Transform.Position =
                new Vector3(side * 4.1f, 1.85f, z);

            pole.Transform.Scale =
                new Vector3(0.075f, 1.85f, 0.075f);

            pole.Tint = new Color4(0.055f, 0.065f, 0.08f, 1);

            // Brat scurt, orientat spre strada.
            var arm = AddObject(
                "Brat LED",
                Shapes.Cube(),
                _nightMaterial
            );

            arm.Transform.Position =
                new Vector3(side * 3.78f, 3.65f, z);

            arm.Transform.Scale =
                new Vector3(0.65f, 0.065f, 0.07f);

            arm.Tint = new Color4(0.055f, 0.065f, 0.08f, 1);

            // Carcasa dreptunghiulara a lampii.
            var housing = AddObject(
                "Carcasa LED",
                Shapes.Cube(),
                _nightMaterial
            );

            housing.Transform.Position =
                new Vector3(side * 3.45f, 3.62f, z);

            housing.Transform.Scale =
                new Vector3(0.70f, 0.12f, 0.25f);

            housing.Tint = new Color4(0.10f, 0.12f, 0.15f, 1);

            // Suprafata luminoasa de sub carcasa.
            _bulbs[i] = AddObject(
                "LED luminos",
                Shapes.Cube(),
                Basic
            );

            _bulbs[i].Transform.Position =
                new Vector3(side * 3.45f, 3.55f, z);

            _bulbs[i].Transform.Scale =
                new Vector3(0.58f, 0.025f, 0.17f);

            _bulbs[i].Tint =
                new Color4(1.0f, 0.88f, 0.65f, 1);

            // Pozitia luminii punctiforme coincide cu LED-ul.
            _lampPositions[i] =
                new Vector3(side * 3.45f, 3.50f, z);

            _lampTweens[i] = Tween.Float(
                1.0f,
                1.0f,
                LampAnimationDuration,
                Easing.EaseInOut
            );
        }

        // LUNA
        var moon = AddObject(
            "Luna",
            Shapes.Sphere(0.8f, 24, 16),
            Basic
        );

        moon.Transform.Position = new Vector3(-5.0f, 8.0f, -8.0f);
        moon.Tint = new Color4(0.75f, 0.82f, 1.0f, 1);
    }


    private void AddBuilding(
        string name,
        Vector3 position,
        Vector3 scale,
        Color4 color)
    {
        var building = AddObject(
            name,
            Shapes.Cube(),
            _nightMaterial
        );

        building.Transform.Position = position;
        building.Transform.Scale = scale;
        building.Tint = color;
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);

        // Pornim animația la apăsarea tastei L.
        if (input.WasPressed("toggle-lamps"))
        {
            _lampsOn = !_lampsOn;
            _sequenceElapsed = 0.0f;
            _sequenceActive = true;

            float target = _lampsOn ? 1.0f : 0.0f;

            for (int i = 0; i < 4; i++)
            {
                _lampTweens[i].GoTo(target, LampAnimationDuration);
            }
        }

        // Actualizăm felinarele succesiv, folosind timpul jocului.
        if (_sequenceActive)
        {
            _sequenceElapsed += dt;

            for (int i = 0; i < 4; i++)
            {
                if (_sequenceElapsed >= i * LampDelay)
                {
                    _lampTweens[i].Update(dt);
                    _lampPowers[i] = _lampTweens[i].Scalar;

                    float brightness = 0.15f + 0.85f * _lampPowers[i];

                    _bulbs[i].Tint = new Color4(
                        brightness,
                        brightness * 0.85f,
                        brightness * 0.45f,
                        1.0f
                    );
                }
            }

            bool finished = true;

            for (int i = 0; i < 4; i++)
            {
                if (!_lampTweens[i].IsFinished)
                    finished = false;
            }

            if (finished)
                _sequenceActive = false;
        }
    }

    public override void SetFrameUniforms(UniformSet frame)
    {
        // Poziția privitorului.
        frame.Set("uViewPos", Camera.Position);

        // Lumina ambientală.
        frame.Set("uAmbient", new Vector3(0.045f, 0.055f, 0.10f));

        // Luna - lumină direcțională.
        frame.Set("uMoonDir", _moonDirection);
        frame.Set("uMoonColor", new Vector3(0.55f, 0.65f, 1.0f));
        frame.Set("uMoonStrength", 0.35f);

        // Cele patru lumini punctiforme.
        for (int i = 0; i < 4; i++)
        {
            frame.Set($"uLampPos[{i}]", _lampPositions[i]);
            frame.Set($"uLampPower[{i}]", _lampPowers[i]);
        }

        frame.Set("uLampColor", new Vector3(1.0f, 0.72f, 0.35f));

        // Lanterna este atașată camerei.
        frame.Set("uSpotPos", Camera.Position);

        Vector3 spotDirection =
            Vector3.Normalize(Camera.Target - Camera.Position);

        frame.Set("uSpotDir", spotDirection);
        frame.Set("uSpotPower", 1.0f);
        frame.Set("uSpotAngle", 22.0f);
    }

    public override IEnumerable<string> Describe()
    {
        yield return "Scena de noapte cu iluminare Blinn-Phong.";
        yield return "Lumina lunii: directionala, albastru-alb.";
        yield return "Felinare: 4 lumini punctiforme cu atenuare.";
        yield return "Lanterna: spot atasat camerei.";
        yield return $"Felinare: {(_lampsOn ? "aprinse" : "stinse")}.";
        yield return "Tasta L schimba starea felinarelor.";
        yield return "Parametri: uKs si uShininess.";
    }
}
