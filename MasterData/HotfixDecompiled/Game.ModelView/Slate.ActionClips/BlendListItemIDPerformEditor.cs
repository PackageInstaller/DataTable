namespace Slate.ActionClips
{
	[Serializable]
	[ExecuteAlways]
	public class BlendListItemIDPerformEditor : BlendListItemIDPerform
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorCameraAsset, ValueDropdownItem> <>9__9_0;

			internal ValueDropdownItem <CamIDConfig>b__9_0(CEditorCameraAsset x)
			{
				return new ValueDropdownItem($"{((CEditorCameraAsset)(x)).ID}-{((CEditorCameraAsset)(x)).Detail}", ((CEditorCameraAsset)(x)).ID);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_1
		{
			public int derTempID;

			internal bool <CamIDConfig>b__4(CEditorCameraAsset x)
			{
				return StorySceneToolsKit.CameraIsUnderStationTemplate((derTempID), (((CEditorCameraAsset)(x)).ID));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_2
		{
			public int derTempID;

			internal bool <CamIDConfig>b__6(CEditorCameraAsset x)
			{
				return StorySceneToolsKit.CameraIsUnderStationTemplate((derTempID), (((CEditorCameraAsset)(x)).ID));
			}
		}

		[SerializeField]
		public int camIDSelect;

		private string _targetTag { get; set; }

		private int _templateID { get; set; }

		private IEnumerable CamIDConfig()
		{
			int num = 4;
			LogicCameraGroupInfo logicCameraGroupInfo = default;
			<>c__DisplayClass9_2 obj2 = default;
			List<CEditorCameraAsset> list = default;
			<>c__DisplayClass9_1 obj4 = default;
			LogicCameraGroupInfo logicCameraGroupInfo3 = default;
			<>c__DisplayClass9_1 obj7 = default;
			int num5 = default;
			<>c__DisplayClass9_2 obj6 = default;
			int num4 = default;
			<>c__DisplayClass9_2 obj9 = default;
			int derTempID = default;
			List<CEditorCameraAsset> list3 = default;
			<>c__DisplayClass9_1 obj10 = default;
			int derTempID2 = default;
			LogicCameraGroupInfo logicCameraGroupInfo2 = default;
			Func<CEditorCameraAsset, ValueDropdownItem> func = default;
			while (true)
			{
				<>c__DisplayClass9_2 obj;
				int num2;
				List<CEditorCameraAsset> list2;
				Func<CEditorCameraAsset, ValueDropdownItem> func2;
				<>c__DisplayClass9_1 obj3;
				int num3;
				switch (num)
				{
				case 13:
					logicCameraGroupInfo = StationTemplateManager.instance.logicCameraGroups.Find((LogicCameraGroupInfo x) => x.targetSlotsTag == ((BlendListItemIDPerformEditor)(this)).GetTargetTag());
					num = ((logicCameraGroupInfo != null) ? 15 : 1);
					break;
				case 12:
					obj = obj2;
					num2 = 0;
					goto IL_03b4;
				case 3:
					list2 = list;
					func2 = (<>c.<>9__9_0 = (CEditorCameraAsset x) => new ValueDropdownItem($"{((CEditorCameraAsset)(x)).ID}-{((CEditorCameraAsset)(x)).Detail}", ((CEditorCameraAsset)(x)).ID));
					goto IL_03d4;
				case 6:
					obj3 = obj4;
					num3 = logicCameraGroupInfo3.templateID;
					goto IL_0388;
				case 1:
					obj7 = new <>c__DisplayClass9_1();
					num5 = ((BlendListItemIDPerformEditor)(this))._templateID;
					if (num5 == 0)
					{
						num5 = 10000;
					}
					num = 14;
					break;
				case 17:
					obj6 = new <>c__DisplayClass9_2();
					num4 = ((BlendListItemIDPerformEditor)(this))._templateID;
					if (num4 == 0)
					{
						num4 = 10000;
					}
					num = 0;
					break;
				default:
					if ((UnityEngine.Object)(StationTemplateManager.instance) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_02a2;
				case 10:
					if (StationTemplateManager.instance.logicCameraGroups.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 13;
						break;
					}
					goto IL_02a2;
				case 9:
					if (StationTemplateManager.instance.logicCameraGroups != null)
					{
						num = 10;
						break;
					}
					goto IL_02a2;
				case 2:
					obj9.derTempID = derTempID;
					list3 = ((IEnumerable<CEditorCameraAsset>)(((IEnumerable<CEditorCameraAsset>)(((TbCEditorCameraAsset)(((Tables)(CfgManager.tables)).TbCEditorCameraAsset)).DataList)).Where((Func<CEditorCameraAsset, bool>)(new Func<CEditorCameraAsset, bool>(obj6.<CamIDConfig>b__6))))).ToList();
					goto IL_012d;
				case 7:
					obj10.derTempID = derTempID2;
					list3 = ((IEnumerable<CEditorCameraAsset>)(((IEnumerable<CEditorCameraAsset>)(((TbCEditorCameraAsset)(((Tables)(CfgManager.tables)).TbCEditorCameraAsset)).DataList)).Where((Func<CEditorCameraAsset, bool>)(new Func<CEditorCameraAsset, bool>(obj7.<CamIDConfig>b__4))))).ToList();
					goto IL_012d;
				case 11:
					obj = obj2;
					num2 = logicCameraGroupInfo2.templateID;
					goto IL_03b4;
				case 14:
				{
					logicCameraGroupInfo3 = StationTemplateManager.GetTargetSlotsListV3((num5)).Find((LogicCameraGroupInfo x) => x.targetSlotsTag == ((BlendListItemIDPerformEditor)(this)).GetTargetTag());
					<>c__DisplayClass9_1 obj8 = obj7;
					if (logicCameraGroupInfo3 != null)
					{
						obj4 = obj8;
						num = 6;
					}
					else
					{
						obj4 = obj8;
						num = 8;
					}
					break;
				}
				case 0:
				{
					logicCameraGroupInfo2 = StationTemplateManager.GetTargetSlotsListV3((num4)).Find((LogicCameraGroupInfo x) => x.targetSlotsTag == ((BlendListItemIDPerformEditor)(this)).GetTargetTag());
					<>c__DisplayClass9_2 obj5 = obj6;
					if (logicCameraGroupInfo2 != null)
					{
						obj2 = obj5;
						num = 11;
					}
					else
					{
						obj2 = obj5;
						num = 12;
					}
					break;
				}
				case 15:
				{
					int targetStationTemplateID = logicCameraGroupInfo.templateID;
					list3 = ((IEnumerable<CEditorCameraAsset>)(((IEnumerable<CEditorCameraAsset>)(((TbCEditorCameraAsset)(((Tables)(CfgManager.tables)).TbCEditorCameraAsset)).DataList)).Where((Func<CEditorCameraAsset, bool>)((Func<CEditorCameraAsset, bool>)((CEditorCameraAsset x) => StorySceneToolsKit.CameraIsUnderStationTemplate((targetStationTemplateID), (((CEditorCameraAsset)(x)).ID))))))).ToList();
					goto IL_012d;
				}
				case 8:
					obj3 = obj4;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0388;
				case 16:
					list2 = list3;
					func2 = <>c.<>9__9_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 3;
						break;
					}
					goto IL_03d4;
				case 5:
					{
						return ((IEnumerable<CEditorCameraAsset>)(list)).Select((Func<CEditorCameraAsset, ValueDropdownItem>)(func));
					}
					IL_03d4:
					func = func2;
					list = list2;
					num = 5;
					break;
					IL_03b4:
					derTempID = num2;
					obj9 = obj;
					num = 2;
					break;
					IL_012d:
					num = 16;
					break;
					IL_0388:
					derTempID2 = num3;
					obj10 = obj3;
					num = 7;
					break;
					IL_02a2:
					num = 17;
					break;
				}
			}
		}

		private string GetTargetTag()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BlendListItemIDPerformEditor)(this))._targetTag != null)
					{
						break;
					}
					return null;
				case 1:
					return ((BlendListItemIDPerformEditor)(this))._targetTag;
				}
				num = 1;
			}
		}

		public void SetTargetTag(string targetTag)
		{
			((BlendListItemIDPerformEditor)(this))._targetTag = (string)(targetTag);
		}

		public void SetTemplateID(int templateID)
		{
			((BlendListItemIDPerformEditor)(this))._templateID = (templateID);
		}

		public void OnCamIDSelectChange()
		{
			camID = camIDSelect;
		}
	}
}
