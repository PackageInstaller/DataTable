namespace VGame.YIUI.RubbingAssist
{
	public sealed class SetImgRubb : SetImgRubbBase
	{
		private const int MAX_20_SLOTS = 20;

		private System.Action _clickCallback;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((SetImgRubbBase)(this)).u_ComRubbingAddButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickAddRubb)));
		}

		private void OnClickAddRubb()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action();
					return;
				}
				System.Action clickCallback = _clickCallback;
				if (clickCallback == null)
				{
					action = clickCallback;
					num = 2;
				}
				else
				{
					action = clickCallback;
					num = 1;
				}
			}
		}

		public void SetAddBtnAudio(int soundId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((SetImgRubbBase)(this)).u_ComRubbingAddButtonUIButton) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((SetImgRubbBase)(this)).u_ComRubbingAddButtonUIButton.btnAudioId = soundId;
					return;
				}
				num = 0;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			_clickCallback = null;
		}

		public void SetClickAddRubbCallback(System.Action clickCallback)
		{
			_clickCallback = clickCallback;
		}

		public void SetAddButtonVisible(bool visible)
		{
			((GameObject)(((UnityEngine.Component)(((SetImgRubbBase)(this)).u_ComRubbingAddButtonUIButton)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetAddButtonClickable(bool clickable)
		{
			int num = 1;
			SetImgRubb setImgRubb3 = default;
			SetImgRubb setImgRubb = default;
			int num2 = default;
			while (true)
			{
				SetImgRubb setImgRubb2;
				int num3;
				switch (num)
				{
				case 3:
					setImgRubb2 = setImgRubb3;
					num3 = 1;
					goto IL_005a;
				case 0:
					setImgRubb2 = setImgRubb3;
					num3 = 0;
					goto IL_005a;
				case 2:
					{
						((SetImgRubbBase)(setImgRubb)).ApplyStateIsclick((SetImgRubbBase.EIsclick)(num2));
						return;
					}
					IL_005a:
					num2 = num3;
					setImgRubb = setImgRubb2;
					num = 2;
					continue;
				}
				if (!clickable)
				{
					setImgRubb3 = this;
					num = 3;
				}
				else
				{
					setImgRubb3 = this;
					num = 0;
				}
			}
		}

		public void UpdateRubbingSlots(int rubbingCount, int rubbingSlot, bool isPlayNewSlotEffect = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PowerProgress40)(((SetImgRubbBase)(this)).u_UIPowerProgress40)).SetProgress((rubbingCount), (rubbingSlot), (-1));
					return;
				case 2:
					((PowerProgress20)(((SetImgRubbBase)(this)).u_UIPowerProgress20)).SetProgress((rubbingCount), (rubbingSlot), (-1));
					return;
				}
				bool flag = rubbingSlot > 20;
				((GameObject)(((UnityEngine.Component)(((SetImgRubbBase)(this)).u_ComProgress20RectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((SetImgRubbBase)(this)).u_ComProgress40RectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				num = (flag ? 0 : 2);
			}
		}
	}
}
