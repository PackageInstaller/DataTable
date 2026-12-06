using UnityEngine;

[ExecuteInEditMode]
public class NailIt : MonoBehaviour
{
	public bool Nail_X = true;

	public bool Nail_Y = true;

	public bool Nail_Z = true;

	private Vector3 _oriPosition = Vector3.zero;

	private Vector3 _oriAngle = Vector3.zero;

	private bool _inited;

	private void LateUpdate()
	{
		if (!_inited)
		{
			Init();
			_inited = true;
		}
		else
		{
			Nail();
		}
	}

	public void Nail()
	{
		if (transform.position != _oriPosition)
		{
			transform.position = new Vector3(Nail_X ? _oriPosition.x : transform.position.x, Nail_Y ? _oriPosition.y : transform.position.y, Nail_Z ? _oriPosition.z : transform.position.z);
		}
		if (transform.eulerAngles != _oriAngle)
		{
			transform.eulerAngles = _oriAngle;
		}
	}

	public void Init()
	{
		_oriPosition = transform.position;
		_oriAngle = transform.eulerAngles;
	}
}
