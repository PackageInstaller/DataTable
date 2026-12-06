using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
internal class CameraDistanceHelper : MonoBehaviour
{
	public float LeftTop;

	public float RightTop;

	public float LeftBottom;

	public float RightBottom;

	public float LeftCenter;

	public float RightCenter;

	public float BottomCenter;

	public float TopCenter;

	private Camera OKFPOCEIBBH;

	private void Awake()
	{
		OKFPOCEIBBH = GetComponent<Camera>();
	}

	private void Update()
	{
		Vector3 position = transform.position;
		Vector3 b = AJOOKCLJMAP.GHPGJAFGAKD(OKFPOCEIBBH, 0f, 0f, 0f);
		LeftBottom = Vector3.Distance(position, b);
		Vector3 b2 = AJOOKCLJMAP.GHPGJAFGAKD(OKFPOCEIBBH, Screen.width, 0f, 0f);
		RightBottom = Vector3.Distance(position, b2);
		Vector3 b3 = AJOOKCLJMAP.GHPGJAFGAKD(OKFPOCEIBBH, 0f, Screen.height, 0f);
		LeftTop = Vector3.Distance(position, b3);
		Vector3 b4 = AJOOKCLJMAP.GHPGJAFGAKD(OKFPOCEIBBH, Screen.width, Screen.height, 0f);
		RightTop = Vector3.Distance(position, b4);
		Vector3 b5 = AJOOKCLJMAP.GHPGJAFGAKD(OKFPOCEIBBH, 0f, (float)Screen.height * 0.5f, 0f);
		LeftCenter = Vector3.Distance(position, b5);
		Vector3 b6 = AJOOKCLJMAP.GHPGJAFGAKD(OKFPOCEIBBH, Screen.width, (float)Screen.height * 0.5f, 0f);
		RightCenter = Vector3.Distance(position, b6);
		Vector3 b7 = AJOOKCLJMAP.GHPGJAFGAKD(OKFPOCEIBBH, (float)Screen.width * 0.5f, 0f, 0f);
		BottomCenter = Vector3.Distance(position, b7);
		Vector3 b8 = AJOOKCLJMAP.GHPGJAFGAKD(OKFPOCEIBBH, (float)Screen.width * 0.5f, Screen.height, 0f);
		TopCenter = Vector3.Distance(position, b8);
	}

	public CameraDistanceHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
