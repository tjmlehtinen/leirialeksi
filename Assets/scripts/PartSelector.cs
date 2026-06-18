using UnityEngine;

public class PartSelector : MonoBehaviour
{
    public Sprite[] parts;
    private SpriteRenderer partRenderer;
    private int currentIndex = 0;

    void Awake()
    {
        partRenderer = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
     //Debug.Log("scripti objektissa"+ name);   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void VaihdaOsa()
    {
       currentIndex = (currentIndex + 1) % parts.Length;
       partRenderer.sprite = parts[currentIndex];
    }

    public int GetIndex()
    {
        return currentIndex;
    }

    public void SetIndex(int i)
    {
        currentIndex = i;
        partRenderer.sprite = parts[currentIndex];
    }
}

