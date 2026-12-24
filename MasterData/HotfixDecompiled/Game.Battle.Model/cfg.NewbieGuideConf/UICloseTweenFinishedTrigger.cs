namespace cfg.NewbieGuideConf
{
	[Serializable]
	[Name("UI关闭动画结束触发", 0)]
	public sealed class UICloseTweenFinishedTrigger : GuideTriggerBase
	{
		[fsSerializeAs("PanelOrViewName")]
		[LubanName("PanelOrViewName")]
		private string __PanelOrViewName;

		[fsSerializeAs("UIPkgName")]
		[LubanName("UIPkgName")]
		private string __UIPkgName;

		public const int __ID__ = 2099658579;

		public string PanelOrViewName
		{
			get
			{
				return __PanelOrViewName;
			}
			set
			{
				__PanelOrViewName = value;
			}
		}

		public string UIPkgName
		{
			get
			{
				return __UIPkgName;
			}
			set
			{
				__UIPkgName = value;
			}
		}

		public UICloseTweenFinishedTrigger(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.NewbieGuideConf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.NewbieGuideConf.UICloseTweenFinishedTrigger)(this)).UIPkgName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.NewbieGuideConf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.NewbieGuideConf.UICloseTweenFinishedTrigger)(this)).UIPkgName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static UICloseTweenFinishedTrigger DeserializeUICloseTweenFinishedTrigger(ByteBuf _buf)
		{
			return new UICloseTweenFinishedTrigger(_buf);
		}

		public override int GetTypeId()
		{
			return 2099658579;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.NewbieGuideConf.GuideTriggerBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.NewbieGuideConf.GuideTriggerBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ PanelOrViewName:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.NewbieGuideConf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName;
			array[2] = ",UIPkgName:";
			array[3] = ((cfg.NewbieGuideConf.UICloseTweenFinishedTrigger)(this)).UIPkgName;
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.NewbieGuideConf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName.ToString();
		}
	}
}
