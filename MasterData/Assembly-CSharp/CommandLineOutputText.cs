using UnityEngine;

public class CommandLineOutputText : MonoBehaviour
{
	public RectTransform output;

	private void Awake()
	{
	}

	private void Update()
	{
		ChangePosition();
	}

	public void ChangePosition()
	{
		if (output.offsetMin.y >= 0f)
		{
			output.offsetMin = new Vector2(output.offsetMin.x, 4f);
		}
	}
}
