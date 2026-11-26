using UnityEngine;

[ExecuteAlways]
public class LineRendererLink : MonoBehaviour
{
	public Transform startTrans;

	public Transform endTrans;

	public LineRenderer line;

	public float widthMulti = 1f;

	private void OnEnable()
	{
		if (line == null && !Application.isPlaying)
		{
			TryGetComponent<LineRenderer>(out line);
		}
	}

	private void Update()
	{
		if (!(line == null))
		{
			line.widthMultiplier = widthMulti;
			if (!(startTrans == null) && !(endTrans == null))
			{
				line.SetPosition(0, startTrans.position);
				line.SetPosition(1, endTrans.position);
			}
		}
	}
}
