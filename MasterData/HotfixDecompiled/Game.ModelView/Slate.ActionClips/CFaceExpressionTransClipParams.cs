namespace Slate.ActionClips
{
	[Serializable]
	public class CFaceExpressionTransClipParams
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorFaceExpression, ValueDropdownItem> <>9__1_0;

			internal ValueDropdownItem <EmoConfig>b__1_0(CEditorFaceExpression x)
			{
				return new ValueDropdownItem($"{((CEditorFaceExpression)(x)).ID} [ {((CEditorFaceExpression)(x)).Detail} ]", ((CEditorFaceExpression)(x)).ID);
			}
		}

		[SerializeField]
		public int expressionID;

		private string _expressionName;

		[SerializeField]
		[Range(0f, 5f)]
		public float fadeInTime;

		[SerializeField]
		[Range(0f, 5f)]
		public float fadeOutTime;

		[SerializeField]
		[Tooltip("仅对启用了「眼高光序列帧」的表情生效；不勾选则使用表情配置里的默认播放速度")]
		public bool overrideEyeSpeed;

		[SerializeField]
		public float eyeSpeed = 1270270880;

		private IEnumerable EmoConfig()
		{
			int num = 0;
			List<CEditorFaceExpression> list = default;
			Func<CEditorFaceExpression, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorFaceExpression> list2;
				Func<CEditorFaceExpression, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__1_0 = (CEditorFaceExpression x) => new ValueDropdownItem($"{((CEditorFaceExpression)(x)).ID} [ {((CEditorFaceExpression)(x)).Detail} ]", ((CEditorFaceExpression)(x)).ID));
					goto IL_006f;
				default:
					list2 = ((TbCEditorFaceExpression)(((Tables)(CfgManager.tables)).TbCEditorFaceExpression)).DataList;
					func2 = <>c.<>9__1_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_006f;
				case 1:
					{
						return ((IEnumerable<CEditorFaceExpression>)(list)).Select((Func<CEditorFaceExpression, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public string GetExpressionName()
		{
			int num = 4;
			CEditorFaceExpression cEditorFaceExpression = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cEditorFaceExpression = ((TbCEditorFaceExpression)(((Tables)(CfgManager.tables)).TbCEditorFaceExpression)).GetOrDefault((expressionID));
					if (cEditorFaceExpression != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					if (((CEditorFaceExpression)(cEditorFaceExpression)).IsReady)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
				{
					string text = ((CEditorFaceExpression)(cEditorFaceExpression)).FileName;
					if (string.IsNullOrEmpty(text))
					{
						return null;
					}
					return text;
				}
				default:
					num = (string.IsNullOrEmpty(_expressionName) ? 2 : 1);
					continue;
				case 1:
					return _expressionName;
				}
				break;
			}
			return null;
		}

		public void OnExpressionChange()
		{
			_expressionName = null;
		}
	}
}
