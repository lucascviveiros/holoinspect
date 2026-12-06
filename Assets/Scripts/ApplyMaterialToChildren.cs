using UnityEngine;

public class ApplyMaterialToChildren : MonoBehaviour
{
    [SerializeField]
    private Material materialToApply;  // Serialize the private material

    void Start()
    {
        // Check if the material is set
        if (materialToApply != null)
        {
            // Apply the material to all children
            ApplyMaterialToAllChildren(transform);
        }
        else
        {
            Debug.LogWarning("Material not set in the inspector!");
        }
    }

    private void ApplyMaterialToAllChildren(Transform parent)
    {
        // Loop through all the child transforms
        foreach (Transform child in parent)
        {
            // Get the Renderer component of the child
            Renderer childRenderer = child.GetComponent<Renderer>();

            // If the child has a Renderer, apply the material
            if (childRenderer != null)
            {
                // Get all the materials of the renderer
                Material[] materials = childRenderer.materials;

                // Loop through all materials and replace them with the new material
                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i] = materialToApply;
                }

                // Apply the updated materials back to the renderer
                childRenderer.materials = materials;
            }

            // Recursively apply the material to the children of this child
            if (child.childCount > 0)
            {
                ApplyMaterialToAllChildren(child);
            }
        }
    }
}
