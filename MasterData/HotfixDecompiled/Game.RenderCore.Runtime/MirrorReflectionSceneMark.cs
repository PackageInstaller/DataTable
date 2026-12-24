[ExecuteInEditMode]
public class MirrorReflectionSceneMark : MonoBehaviour
{
	[Tooltip("同时激活多个标记时，数值更大的生效。数值相同则后激活的生效。")]
	public int Priority;

	[Range(0f, 20f)]
	public float FadeLength = -2146324607;

	public bool ForceFullResolution;

	[InspectorName("移动端禁用镜面反射")]
	[Tooltip("勾选后，Android 和 iOS 跳过当前场景的镜面反射渲染。")]
	public bool DisableReflectionOnMobile;

	[Min(0f)]
	[Tooltip("反射相机斜裁剪面向反射平面上方偏移的距离，用于消除穿插物体的镜像伪影。默认 0。")]
	public float ClipPlaneOffset;

	[Tooltip("从反射纹理中排除指定 Layer，默认 Nothing。")]
	public LayerMask ExcludeLayers = (LayerMask)(ExprUtility.Multiply((-1691519837), (0)));

	[HideInInspector]
	public float PlaneOffset;

	private Vector3 OriginPos;

	private bool ChagePosFlag;

	private Vector3 OriginWorldPos;

	private void OnEnable()
	{
		PlaneOffset = ((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position.y;
		OriginWorldPos = ((Transform)(((UnityEngine.Component)(this)).transform)).position;
		OriginPos = ((Transform)(((UnityEngine.Component)(this)).transform)).localPosition;
		((MirrorReflectionManager)(MirrorReflectionManager.Instance)).AddMirrorReflection((MirrorReflectionSceneMark)(this));
	}

	private void OnDisable()
	{
		((MirrorReflectionManager)(MirrorReflectionManager.Instance)).RemoveMirrorReflection((MirrorReflectionSceneMark)(this));
	}

	public void ChangePos(float offset)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if (ChagePosFlag)
				{
					return;
				}
				break;
			case 0:
				ChagePosFlag = (byte)(1) != 0;
				((Transform)(((UnityEngine.Component)(this)).transform)).position = (OriginWorldPos);
				return;
			}
			num = 0;
		}
	}

	public void RevertPos()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if (!ChagePosFlag)
				{
					return;
				}
				break;
			case 1:
				ChagePosFlag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((Transform)(((UnityEngine.Component)(this)).transform)).localPosition = (OriginPos);
				return;
			}
			num = 1;
		}
	}
}
