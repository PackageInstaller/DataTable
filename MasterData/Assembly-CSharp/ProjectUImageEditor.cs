using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class ProjectUImageEditor : MonoBehaviour
{
	private Image Image;

	[SerializeField]
	public float Threshold;

	[SerializeField]
	public float Threshold1;

	[SerializeField]
	public Color color;

	[SerializeField]
	public Material material;

	private int ThresholdID;

	private int Threshold1ID;

	private int ColorID;

	private void OnEnable()
	{
		Image = GetComponent<Image>();
		Image.material = ((material != null) ? material : Image.defaultMaterial);
	}

	private void Update()
	{
		ThresholdID = Shader.PropertyToID("_Threshold");
		Threshold1ID = Shader.PropertyToID("_Threshold1");
		ColorID = Shader.PropertyToID("_Color");
		Image.material.SetFloat(ThresholdID, Threshold);
		Image.material.SetFloat(Threshold1ID, Threshold1);
		Image.material.SetColor(ColorID, color);
	}
}
