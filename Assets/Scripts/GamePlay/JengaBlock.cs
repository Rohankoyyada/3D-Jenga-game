using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class JengaBlock : MonoBehaviour
{
    public BlockType blockType;

    private TextMeshPro label;

    public void Initialize(BlockType type, Material mat)
    {
        blockType = type;
        GetComponent<Renderer>().material = mat;

        CreateLabel();
    }

    private void CreateLabel()
    {
        GameObject textObj = new GameObject("BlockLabel");
        textObj.transform.SetParent(transform);

        // Position ABOVE the block
        textObj.transform.localPosition = new Vector3(0, 0.35f, 0);
        textObj.transform.localRotation = Quaternion.identity;
        textObj.transform.localScale = Vector3.one * 0.2f;

        label = textObj.AddComponent<TextMeshPro>();

        // VERY IMPORTANT SETTINGS
        label.text = GetLabelText(blockType);
        label.fontSize = 10;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;

        // Make text readable on any block
        label.enableWordWrapping = false;
        label.outlineWidth = 0.2f;
        label.outlineColor = Color.black;

        // Force mesh update
        label.ForceMeshUpdate();

        // Make label face the camera
        textObj.AddComponent<FaceCamera>();
    }

    private string GetLabelText(BlockType type)
    {
        return type switch
        {
            BlockType.Glass => "Novice",
            BlockType.Wood => "Average",
            BlockType.Stone => "Expert",
            _ => ""
        };
    }

    private void OnMouseDown()
    {
        if (blockType == BlockType.Glass)
        {
            Destroy(gameObject);
        }
    }
}
