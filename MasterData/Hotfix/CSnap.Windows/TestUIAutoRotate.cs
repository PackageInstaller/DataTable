using UnityEngine;

public class TestUIAutoRotate : MonoBehaviour
{
	public Vector3 EulerAngleSpeed;

	private void Awake()
	{
		Debug.LogError("测试脚本\"TestUIAutoRotate\",不能挂在object " + gameObject.name + "上！请用\"UIAutoRotate\"代替！！！！");
	}

	private void Update()
	{
		if (EulerAngleSpeed != Vector3.zero)
		{
			transform.localRotation = Quaternion.Euler(EulerAngleSpeed * Time.deltaTime) * transform.localRotation;
		}
	}
}
