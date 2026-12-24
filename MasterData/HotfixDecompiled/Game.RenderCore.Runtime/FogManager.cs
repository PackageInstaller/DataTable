[ExecuteInEditMode]
public class FogManager : VGameSceneComponentBase, IStaticComponentPriority
{
	[SerializeField]
	public int _priority;

	[SerializeField]
	public FOG_MODE fogMode = (FOG_MODE)ExprUtility.Xor((-2097817526), (-2097817525));

	public Color fogColorFade;

	public float fogStartDistance;

	public float fogEndDistance;

	[Space(10f)]
	public Color fogColor;

	public float fogAmbient;

	public float fogDensity;

	[Space(10f)]
	public float fogHeight;

	public float fogHeightSize;

	public float fogSolidDistance;

	[Space(10f)]
	public Texture3D fog3DTexture;

	public float fogScale;

	public float fogVerticalRoughness;

	public int fogRayCount = 32;

	public float fogMoveX;

	public float fogMoveY;

	public float fogMoveZ;

	public float fogDensityFactor;

	private bool isInitialized;

	public override EVGameSceneComponentType ComponentType { get; } = (EVGameSceneComponentType)2;

	public int Priority => _priority;

	public int InstanceId => ((UnityEngine.Object)(this)).GetInstanceID();

	public bool activeInHierarchy => ((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy;

	protected override void EnableAction()
	{
				goto __obf_state_3_default;
		__obf_state_3_3:
			if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
			{
				goto __obf_state_3_0;
			}
			goto IL_006c;
		__obf_state_3_default:
			if (Application.isPlaying)
			{
				goto __obf_state_3_3;
			}
			goto IL_006c;
		__obf_state_3_0:
			((StaticComponentsManager)(StaticComponentsManager.Instance)).RegisterComponent((IStaticComponentPriority)(this));
			goto IL_006c;
		__obf_state_3_2:
			{
				isInitialized = (byte)(0) != 0;
				((FogManager)(this)).UpdateShaderProperty((((byte)(0))) != 0);
				return;
			}
		IL_006c:
			goto __obf_state_3_2;


	}

	protected override void DisableAction()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 2:
				((StaticComponentsManager)(StaticComponentsManager.Instance)).UnregisterComponent((IStaticComponentPriority)(this));
				return;
			case 3:
				if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			case 0:
				if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
				{
					num = 3;
					continue;
				}
				return;
			}
			Shader.DisableKeyword((string)("_FOG_ON"));
			Shader.DisableKeyword((string)("_FOG_3D_ON"));
			isInitialized = (byte)(0) != 0;
			if (Application.isPlaying)
			{
				num = 0;
				continue;
			}
			return;
		}
	}

	private void OnDestroy()
	{
		int num = 2;
		StaticComponentsManager staticComponentsManager = default;
		while (true)
		{
			switch (num)
			{
			case 3:
			{
				StaticComponentsManager staticComponentsManager2 = StaticComponentsManager.Instance;
				if ((object)staticComponentsManager2 == null)
				{
					staticComponentsManager = staticComponentsManager2;
					num = 0;
				}
				else
				{
					staticComponentsManager = staticComponentsManager2;
					num = 4;
				}
				break;
			}
			case 4:
				((StaticComponentsManager)(staticComponentsManager)).UnregisterComponent((IStaticComponentPriority)(this));
				return;
			case 0:
				return;
			default:
				if (Application.isPlaying)
				{
					num = 1;
					break;
				}
				return;
			case 1:
				if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
				{
					num = 3;
					break;
				}
				return;
			}
		}
	}

	protected override void OnUpdate()
	{
		((FogManager)(this)).UpdateShaderProperty((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
	}

	public void UpdateShaderProperty(bool forceUpdate = false)
	{
		int num = 6;
		while (true)
		{
			switch (num)
			{
			default:
				if (!((Behaviour)(this)).isActiveAndEnabled)
				{
					return;
				}
				num = 1;
				break;
			case 3:
				Shader.DisableKeyword((string)("_FOG_ON"));
				Shader.DisableKeyword((string)("_FOG_3D_ON"));
				goto IL_0075;
			case 1:
				if (!isInitialized || forceUpdate)
				{
					num = 5;
					break;
				}
				return;
			case 0:
				Shader.EnableKeyword((string)("_FOG_ON"));
				Shader.DisableKeyword((string)("_FOG_3D_ON"));
				goto IL_0075;
			case 2:
				Shader.DisableKeyword((string)("_FOG_ON"));
				Shader.EnableKeyword((string)("_FOG_3D_ON"));
				goto IL_0075;
			case 5:
				isInitialized = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				switch (fogMode)
				{
				case FOG_MODE.VOLUMETRIC_3D:
					num = 2;
					goto end_IL_0007;
				case FOG_MODE.OFF:
					num = 3;
					goto end_IL_0007;
				case FOG_MODE.VOLUMETRIC:
					num = 0;
					goto end_IL_0007;
				}
				goto IL_0075;
			case 4:
				{
					Shader.SetGlobalColor((string)("_FogColor"), (fogColor));
					Shader.SetGlobalColor((string)("_FogColorFade"), (fogColorFade));
					Shader.SetGlobalFloat((string)("_FogAmbient"), (fogAmbient));
					Shader.SetGlobalFloat((string)("_FogDensity"), (fogDensity));
					Shader.SetGlobalFloat((string)("_FogStartDistance"), (fogStartDistance));
					Shader.SetGlobalFloat((string)("_FogDensityFactor"), (fogDensityFactor));
					Shader.SetGlobalFloat((string)("_FogEndDistance"), (fogEndDistance));
					Shader.SetGlobalFloat((string)("_FogSolidDistance"), (fogSolidDistance));
					Shader.SetGlobalFloat((string)("_FogHeight"), (fogHeight));
					Shader.SetGlobalFloat((string)("_FogHeightSize"), (fogHeightSize));
					Shader.SetGlobalFloat((string)("_FogMoveX"), (fogMoveX));
					Shader.SetGlobalFloat((string)("_FogMoveY"), (fogMoveY));
					Shader.SetGlobalFloat((string)("_FogMoveZ"), (fogMoveZ));
					Shader.SetGlobalFloat((string)("_FogScale"), (fogScale));
					Shader.SetGlobalFloat((string)("_FogVerticalRoughness"), (fogVerticalRoughness));
					Shader.SetGlobalFloat((string)("_FogRayCount"), (Mathf.Clamp((fogRayCount), (4), (32))));
					return;
				}
				IL_0075:
				num = 4;
				break;
				end_IL_0007:
				break;
			}
		}
	}
}
