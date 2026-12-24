public class StaticComponentsManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <CheckActivationState>d__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private object <>2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <CheckActivationState>d__13(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 != (1)) ? 4 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					num2 = <>1__state;
					num = ((num2 == 0) ? 0 : 2);
					break;
				case 5:
					<>2__current = new WaitForSeconds(-300083321);
					<>1__state = 1;
					return (byte)(1) != 0;
				case 0:
					<>1__state = -1;
					goto IL_0056;
				case 3:
					{
						<>1__state = -1;
						((ExclusiveComponentManager<GlobalLightingManager>)(globalLightingManager)).updateChildList();
						((ExclusiveComponentManager<BattleSceneHelper>)(battleSceneHelper)).updateChildList();
						((ExclusiveComponentManager<PrefabLightmapData>)(prefabLightmapData)).updateChildList();
						((ExclusiveComponentManager<FogManager>)(fogManager)).updateChildList();
						((ExclusiveComponentManager<CharMaterialGlobalController>)(charMaterialGlobalController)).updateChildList();
						goto IL_0056;
					}
					IL_0056:
					num = 5;
					break;
				}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private static StaticComponentsManager instance;

	private static ExclusiveComponentManager<GlobalLightingManager> globalLightingManager;

	private static ExclusiveComponentManager<BattleSceneHelper> battleSceneHelper;

	private static ExclusiveComponentManager<PrefabLightmapData> prefabLightmapData;

	private static ExclusiveComponentManager<FogManager> fogManager;

	private static ExclusiveComponentManager<CharMaterialGlobalController> charMaterialGlobalController;

	private static bool isQuit;

	private Coroutine tickComponent;

	public static StaticComponentsManager Instance
	{
		get
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					instance = ((GameObject)(new GameObject("StaticComponentsManager"))).AddComponent<StaticComponentsManager>();
					globalLightingManager = new ExclusiveComponentManager<GlobalLightingManager>();
					battleSceneHelper = new ExclusiveComponentManager<BattleSceneHelper>();
					prefabLightmapData = new ExclusiveComponentManager<PrefabLightmapData>();
					fogManager = new ExclusiveComponentManager<FogManager>();
					charMaterialGlobalController = new ExclusiveComponentManager<CharMaterialGlobalController>();
					((StaticComponentsManager)(instance)).StartCoroutines();
					break;
				default:
					if ((UnityEngine.Object)(instance) == (UnityEngine.Object)(null) && !isQuit)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 0;
			}
			return instance;
		}
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (hasFocus)
		{
			switch (0)
			{
			}
			isQuit = (byte)(0) != 0;
		}
	}

	private void OnApplicationQuit()
	{
				goto __obf_state_4_default;
		__obf_state_4_4:
			if (tickComponent != null)
			{
				goto __obf_state_4_3;
			}
			goto IL_004c;
		__obf_state_4_default:
			isQuit = (byte)(1) != 0;
			if ((UnityEngine.Object)(instance) != (UnityEngine.Object)(null))
			{
				goto __obf_state_4_4;
			}
			goto IL_0022;
		__obf_state_4_3:
			((MonoBehaviour)(this)).StopCoroutine((Coroutine)(tickComponent));
			tickComponent = null;
			goto IL_004c;
		__obf_state_4_2:
			UnityEngine.Object.Destroy((UnityEngine.Object)(instance));
			goto IL_0022;
		__obf_state_4_1:
			{
				instance = null;
				return;
			}
		IL_004c:
			goto __obf_state_4_2;
		IL_0022:
			goto __obf_state_4_1;


	}

	private void StartCoroutines()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if (tickComponent != null)
				{
					return;
				}
				break;
			case 0:
				tickComponent = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((StaticComponentsManager)(this)).CheckActivationState()));
				return;
			}
			num = 0;
		}
	}

	[IteratorStateMachine(typeof(<CheckActivationState>d__13))]
	private IEnumerator CheckActivationState()
	{
		return new <CheckActivationState>d__13(ExprUtility.Multiply((-1691519837), (0)));
	}

	public void RegisterComponent(IStaticComponentPriority component)
	{
				goto __obf_state_5_default;
		__obf_state_5_2:
			((ExclusiveComponentManager<FogManager>)(fogManager)).RegisterComponent((FogManager)(component as FogManager));
			goto IL_004d;
		__obf_state_5_default:
			if (component is GlobalLightingManager)
			{
				goto __obf_state_5_5;
			}
			goto IL_00b7;
		__obf_state_5_3:
			((ExclusiveComponentManager<CharMaterialGlobalController>)(charMaterialGlobalController)).RegisterComponent((CharMaterialGlobalController)(component as CharMaterialGlobalController));
			return;
		__obf_state_5_4:
			((ExclusiveComponentManager<BattleSceneHelper>)(battleSceneHelper)).RegisterComponent((BattleSceneHelper)(component as BattleSceneHelper));
			goto IL_005f;
		__obf_state_5_1:
			if (component is FogManager)
			{
				goto __obf_state_5_2;
			}
			goto IL_004d;
		__obf_state_5_9:
			if (component is PrefabLightmapData)
			{
				goto __obf_state_5_0;
			}
			goto IL_0131;
		__obf_state_5_7:
			if (component is CharMaterialGlobalController)
			{
				goto __obf_state_5_3;
			}
			return;
		__obf_state_5_0:
			((ExclusiveComponentManager<PrefabLightmapData>)(prefabLightmapData)).RegisterComponent((PrefabLightmapData)(component as PrefabLightmapData));
			goto IL_0131;
		__obf_state_5_5:
			((ExclusiveComponentManager<GlobalLightingManager>)(globalLightingManager)).RegisterComponent((GlobalLightingManager)(component as GlobalLightingManager));
			goto IL_00b7;
		__obf_state_5_8:
			{
				if (component is BattleSceneHelper)
				{
					goto __obf_state_5_4;
				}
				goto IL_005f;
			}
		IL_004d:
			goto __obf_state_5_7;
		IL_00b7:
			goto __obf_state_5_8;
		IL_0131:
			goto __obf_state_5_1;
		IL_005f:
			goto __obf_state_5_9;


	}

	public void UnregisterComponent(IStaticComponentPriority component)
	{
		int num = 5;
		while (true)
		{
			switch (num)
			{
			case 1:
				if (component is CharMaterialGlobalController)
				{
					num = 9;
					continue;
				}
				return;
			case 4:
				if (component is BattleSceneHelper)
				{
					num = 6;
					continue;
				}
				break;
			case 6:
				((ExclusiveComponentManager<BattleSceneHelper>)(battleSceneHelper)).UnregisterComponent((BattleSceneHelper)(component as BattleSceneHelper));
				break;
			default:
				if (component is GlobalLightingManager)
				{
					num = 2;
					continue;
				}
				goto IL_004e;
			case 0:
				if (component is FogManager)
				{
					num = 3;
					continue;
				}
				goto IL_0131;
			case 9:
				((ExclusiveComponentManager<CharMaterialGlobalController>)(charMaterialGlobalController)).UnregisterComponent((CharMaterialGlobalController)(component as CharMaterialGlobalController));
				return;
			case 3:
				((ExclusiveComponentManager<FogManager>)(fogManager)).UnregisterComponent((FogManager)(component as FogManager));
				goto IL_0131;
			case 2:
				((ExclusiveComponentManager<GlobalLightingManager>)(globalLightingManager)).UnregisterComponent((GlobalLightingManager)(component as GlobalLightingManager));
				goto IL_004e;
			case 8:
				if (component is PrefabLightmapData)
				{
					num = 7;
					continue;
				}
				goto IL_0046;
			case 7:
				{
					((ExclusiveComponentManager<PrefabLightmapData>)(prefabLightmapData)).UnregisterComponent((PrefabLightmapData)(component as PrefabLightmapData));
					goto IL_0046;
				}
				IL_0046:
				num = 0;
				continue;
				IL_0131:
				num = 1;
				continue;
				IL_004e:
				num = 4;
				continue;
			}
			num = 8;
		}
	}
}
