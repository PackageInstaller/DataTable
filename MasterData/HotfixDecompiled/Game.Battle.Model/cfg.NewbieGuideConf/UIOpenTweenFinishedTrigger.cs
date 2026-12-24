namespace cfg.NewbieGuideConf
{
	[Serializable]
	[Name("UI打开动画结束触发", 0)]
	public sealed class UIOpenTweenFinishedTrigger : GuideTriggerBase
	{
		[fsSerializeAs("PanelOrViewName")]
		[LubanName("PanelOrViewName")]
		private string __PanelOrViewName;

		[fsSerializeAs("UIPkgName")]
		[LubanName("UIPkgName")]
		private string __UIPkgName;

		public const int __ID__ = -248816091;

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

		public UIOpenTweenFinishedTrigger(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.NewbieGuideConf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.NewbieGuideConf.UIOpenTweenFinishedTrigger)(this)).UIPkgName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.NewbieGuideConf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.NewbieGuideConf.UIOpenTweenFinishedTrigger)(this)).UIPkgName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static UIOpenTweenFinishedTrigger DeserializeUIOpenTweenFinishedTrigger(ByteBuf _buf)
		{
			return new UIOpenTweenFinishedTrigger(_buf);
		}

		public override int GetTypeId()
		{
			return -248816091;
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
			array[1] = ((cfg.NewbieGuideConf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName;
			array[2] = ",UIPkgName:";
			array[3] = ((cfg.NewbieGuideConf.UIOpenTweenFinishedTrigger)(this)).UIPkgName;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.NewbieGuideConf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName.ToString();
		}
	}
}
