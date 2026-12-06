# TextMesh3D Examples

## HelloWorld scene

Open **HelloWorld.unity**: a camera, a light and a **Hello World** object showing standing (XY plane), extruded text in Roboto.
Select **Hello World** and change its settings in the inspector; the text updates as you edit.

The object also has **TextMesh3DGenerateOnLoad**, which generates the text when the scene opens and it has no output yet. Save the scene afterwards to keep the generated text. You don't need this component on your own text: it generates as soon as you edit or select it, and saving the scene keeps it.

The material uses the Universal Render Pipeline (URP) Lit shader. In other render pipelines, assign a material that works there.

## TextMesh3DCounter

Updates a TextMesh3D object's text from code while the game runs (a score, timer or counter).

1. Create the text: **GameObject > 3D Object > Text - TextMesh3D**, then choose the font, output type (Spline, Surface or Mesh) and material in the inspector.
2. Add **TextMesh3DCounter** to any GameObject and drag the TextMesh3D object into **Target**.
3. Enter Play mode.

It works in player builds because the font file is stored with the TextMesh3D object when you assign the font in the editor.

### Changing text from your own scripts

```csharp
using Softgraph.TextMesh3D.Runtime;

public TextMesh3DContainer label;   // assign in the inspector

void ShowMessage(string message)
{
    label.Text = message;       // also: Font, Size, Extrusion, Spacing, Kerning, GroupOutput, CurveSegments...
    label.Generate();           // rebuilds the meshes; call it when the text changes, not every frame
}
```

Tips:

- Turn on **Group Output** for text that changes often: everything becomes one mesh on the TextMesh3D object (one draw call, no child objects).
- `Size` is the em size in Unity units: `Size = 1` makes capital letters about 0.7 units tall.
- Use `\n` in the text for line breaks.
- Creating text entirely from code in a build? Assigning `Font` only works in the editor. Use `label.CopyFontFrom(otherText)` or `label.SetFontData(fontBytes)` (for example a `.ttf` renamed to `.bytes`, assigned as a TextAsset).
