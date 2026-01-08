using UnityEngine;

public class TowerBuilder : MonoBehaviour
{
    [Header("References")]
    public GameObject jengaBlockPrefab;
    public Transform towerParent;

    [Header("Materials")]
    public Material glassMat;
    public Material woodMat;
    public Material stoneMat;

    [Header("Settings")]
    public int towerHeight = 10;
    public float blockHeight = 0.5f;
    public float stackSpacing = 1.6f;

   

    public void BuildTower()
    {
        ClearTower();

        for (int stack = 0; stack < 3; stack++)
        {
            for (int i = 0; i < towerHeight; i++)
            {
                Vector3 position = new Vector3(
                    (stack - 1) * stackSpacing,
                    i * blockHeight,
                    0
                );

                GameObject blockObj = Instantiate(
                    jengaBlockPrefab,
                    position,
                    Quaternion.identity,
                    towerParent
                );

                BlockType type = BlockTypeResolver.GetBlockType(stack, i);
                blockObj.GetComponent<JengaBlock>()
                        .Initialize(type, GetMaterial(type));
            }
        }
    }

    private Material GetMaterial(BlockType type)
    {
        return type switch
        {
            BlockType.Glass => glassMat,
            BlockType.Wood => woodMat,
            BlockType.Stone => stoneMat,
            _ => woodMat
        };
    }

    private void ClearTower()
    {
        for (int i = towerParent.childCount - 1; i >= 0; i--)
        {
            Destroy(towerParent.GetChild(i).gameObject);
        }
    }
}
