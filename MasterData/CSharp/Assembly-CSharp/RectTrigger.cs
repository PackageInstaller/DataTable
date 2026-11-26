using System.Text;
using UnityEngine;

public class RectTrigger : MonoBehaviour
{
	public void ResetPRS()
	{
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.Euler(Vector3.zero);
		transform.localScale = Vector3.one;
	}

	public string Export()
	{
		StringBuilder stringBuilder = new StringBuilder("boxTrigger#");
		Vector3 localPosition = transform.localPosition;
		Vector3 eulerAngles = transform.localRotation.eulerAngles;
		Vector3 localScale = transform.localScale;
		stringBuilder.Append(localPosition.x.ToString("f2"));
		stringBuilder.Append(",");
		stringBuilder.Append(localPosition.y.ToString("f2"));
		stringBuilder.Append(",");
		stringBuilder.Append(localPosition.z.ToString("f2"));
		stringBuilder.Append(",");
		stringBuilder.Append(eulerAngles.x.ToString("f2"));
		stringBuilder.Append(",");
		stringBuilder.Append(eulerAngles.y.ToString("f2"));
		stringBuilder.Append(",");
		stringBuilder.Append(eulerAngles.z.ToString("f2"));
		stringBuilder.Append(",");
		stringBuilder.Append(localScale.x.ToString("f2"));
		stringBuilder.Append(",");
		stringBuilder.Append(localScale.y.ToString("f2"));
		stringBuilder.Append(",");
		stringBuilder.Append(localScale.z.ToString("f2"));
		return stringBuilder.ToString();
	}
}
