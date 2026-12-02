
#version 330 core

// Atributele trebuie sa respecte exact ordinea din Mesh.cs
layout(location = 0) in vec3 aPosition;
layout(location = 1) in vec3 aColor;
layout(location = 2) in vec2 aUV;
layout(location = 3) in vec3 aNormal;

// Matricele de transformare
uniform mat4 uModel;
uniform mat4 uView;
uniform mat4 uProjection;
uniform mat3 uNormalMatrix;
uniform vec4 uTint;

// Date transmise fragment shaderului
out vec3 vWorldPos;
out vec3 vNormal;
out vec3 vBase;

void main()
{
    // Pozitia in coordonate globale
    vec4 world = uModel * vec4(aPosition, 1.0);

    vWorldPos = world.xyz;

    // Normala transformata corect
    vNormal = uNormalMatrix * aNormal;

    // Culoarea obiectului, inmultita cu nuanta sa
    vBase = aColor * uTint.rgb;

    gl_Position = uProjection * uView * world;
}
