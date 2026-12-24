namespace VGame.YIUI
{
	public sealed class NewbieGuidePicker : MonoBehaviour
	{
		private static readonly List<RaycastResult> s_results = new List<RaycastResult>();

		private bool _inputWarned;

		private GameObject _lastHovered;

		private const string PreviewPkgName = "NewbieGuideStyle";

		private void OnEnable()
		{
			_lastHovered = null;
		}

		private unsafe void Update()
		{
			switch (0)
			{
			}
			if (!NewbieGuidePickService.Picking)
			{
				return;
			}
			Vector2 vector;
			bool flag;
			int num;
			try
			{
				switch (0)
				{
				default:
					vector = (Vector2)(Input.mousePosition);
					flag = Input.GetMouseButtonDown((0));
					break;
				}
			}
			catch (Exception)
			{
				num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!_inputWarned)
						{
							break;
						}
						return;
					case 0:
						_inputWarned = (byte)(1) != 0;
						UnityEngine.Debug.LogWarning(("[新手引导] 拾取需要启用旧版 Input（Project Settings > Player > Active Input Handling 选 Both 或 Input Manager）。"));
						return;
					}
					num = 0;
				}
			}
			num = 7;
			int num2 = default;
			GameObject gameObject2 = default;
			UnityEngine.EventSystems.EventSystem eventSystem = default;
			GameObject gameObject = default;
						goto __obf_state_109_5;
			__obf_state_109_1:
				if (num2 >= s_results.Count)
				{
					goto IL_01bf;
				}
				goto __obf_state_109_8;
			__obf_state_109_3:
				if (!NewbieGuidePicker.IsPreviewOwned((GameObject)(gameObject2)))
				{
					goto __obf_state_109_5;
				}
				goto IL_0194;
			__obf_state_109_8:
				{
					RaycastResult raycastResult = s_results[num2];
					gameObject2 = ((RaycastResult*)((nint)(&raycastResult)))->gameObject;
					if (!(UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
					{
						goto __obf_state_109_3;
					}
					goto IL_0194;
				}
			__obf_state_109_default:
				eventSystem = UnityEngine.EventSystems.EventSystem.current;
				if (!(UnityEngine.Object)(eventSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_109_9;
				}
				return;
			__obf_state_109_0:
				num2 += 1;
				goto IL_0261;
			__obf_state_109_5:
				gameObject = gameObject2;
				goto IL_01bf;
			__obf_state_109_9:
				{
					PointerEventData pointerEventData = new PointerEventData(eventSystem);
					((PointerEventData)(pointerEventData)).position = (vector);
					PointerEventData pointerEventData2 = pointerEventData;
					s_results.Clear();
					((UnityEngine.EventSystems.EventSystem)(eventSystem)).RaycastAll((PointerEventData)(pointerEventData2), (List<RaycastResult>)(s_results));
					gameObject = null;
					num2 = 0;
					goto IL_0261;
				}
			__obf_state_109_6:
				NewbieGuidePickService.ReportHit((GameObject)(gameObject));
				return;
			__obf_state_109_4:
				((NewbieGuidePicker)(this)).SetHovered((GameObject)(gameObject));
				if (flag)
				{
					goto __obf_state_109_2;
				}
				return;
			__obf_state_109_2:
				{
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto __obf_state_109_6;
				}
			IL_01bf:
				goto __obf_state_109_4;
			IL_0261:
				goto __obf_state_109_1;
			IL_0194:
				goto __obf_state_109_0;


		}

		private void SetHovered(GameObject go)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(go) == (UnityEngine.Object)(_lastHovered))
					{
						return;
					}
					break;
				case 1:
					_lastHovered = go;
					NewbieGuidePickService.ReportHover((GameObject)(go));
					return;
				}
				num = 1;
			}
		}

		private static bool IsPreviewOwned(GameObject go)
		{
			int num = 1;
			UIBindCDETable uIBindCDETable = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return uIBindCDETable.PkgName == "NewbieGuideStyle";
				case 2:
					return (byte)(0) != 0;
				}
				uIBindCDETable = ((GameObject)(go)).GetComponentInParent<UIBindCDETable>();
				num = ((!(UnityEngine.Object)(uIBindCDETable) != (UnityEngine.Object)(null)) ? 2 : 0);
			}
		}
	}
}
