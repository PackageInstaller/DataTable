namespace VGame.YIUI.Common
{
	public sealed class Btn_Tap : Btn_TapBase
	{
		private int AnimNormalHash = Animator.StringToHash((string)("Normal"));

		private int AnimSelectedHash = Animator.StringToHash((string)("Selected"));

		private string _name;

		private Func<Btn_Tap, ETTask> _func;

		public bool isSelect;

		private const int RecordID = 300245;

		private const int TeamID = 300246;

		private const int CoreBoxID = 300247;

		private const int CardID = 300248;

		protected override void Initialize()
		{
			((Btn_Tap)(this)).PlayNormalAnimation((((byte)(1))) != 0);
		}

		public void SetData(string name, Func<Btn_Tap, ETTask> callBack)
		{
			_name = name;
			((UIDataValueBase<string>)(((Btn_TapBase)(this)).u_DataName)).SetValue((string)(_name), (((byte)(0))) != 0, (((byte)(1))) != 0);
			_func = callBack;
		}

		public void SetRedDot(ERedDot key)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Btn_TapBase)(this)).u_ComItem_RedPointVGameRedDotBind) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((VGameRedDotBind)(((Btn_TapBase)(this)).u_ComItem_RedPointVGameRedDotBind)).SetKey((ERedDot)((int)key));
					return;
				}
				num = 0;
			}
		}

		public void UpdateItem(string data, bool selected)
		{
			int num = 3;
			UIDataValueString uIDataValueString = default;
			object obj = default;
			while (true)
			{
				UIDataValueString uIDataValueString2;
				string text;
				switch (num)
				{
				case 4:
					uIDataValueString2 = uIDataValueString;
					text = string.Empty;
					goto IL_00a1;
				case 1:
					((Btn_Tap)(this)).PlaySelectAnimation((((byte)(1))) != 0);
					return;
				default:
					uIDataValueString2 = ((Btn_TapBase)(this)).u_DataName;
					text = data;
					if (text == null)
					{
						obj = text;
						uIDataValueString = uIDataValueString2;
						num = 4;
						break;
					}
					goto IL_00a1;
				case 0:
					((UIDataValueBase<string>)(uIDataValueString)).SetValue((string)(obj), (((byte)(0))) != 0, (((byte)(1))) != 0);
					num = ((!selected) ? 2 : 1);
					break;
				case 2:
					{
						((Btn_Tap)(this)).PlayNormalAnimation((((byte)(1))) != 0);
						return;
					}
					IL_00a1:
					obj = text;
					uIDataValueString = uIDataValueString2;
					num = 0;
					break;
				}
			}
		}

		public void UpdateSelectState(bool selected)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Btn_Tap)(this)).PlaySelectAnimation((((byte)(0))) != 0);
					return;
				case 0:
					((Btn_Tap)(this)).PlayNormalAnimation((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				if (isSelect == selected)
				{
					return;
				}
				num = (selected ? 2 : 0);
			}
		}

		public void PlaySelectAnimation(bool isSetStatus = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					isSelect = (byte)(1) != 0;
					num = ((!isSetStatus) ? 0 : 2);
					break;
				case 2:
					((Animator)(((Btn_TapBase)(this)).u_ComBtn_DataAnimator)).Play((AnimSelectedHash), (ExprUtility.Multiply((-1691519837), (0))), (1908845755));
					((Animator)(((Btn_TapBase)(this)).u_ComBtn_DataAnimator)).Update((1913848805));
					return;
				case 0:
					((Animator)(((Btn_TapBase)(this)).u_ComBtn_DataAnimator)).Play((AnimSelectedHash), (0), (1913848805));
					return;
				}
			}
		}

		public void PlayNormalAnimation(bool isSetStatus = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					isSelect = (byte)(0) != 0;
					num = ((!isSetStatus) ? 1 : 2);
					break;
				case 2:
					((Animator)(((Btn_TapBase)(this)).u_ComBtn_DataAnimator)).Play((AnimNormalHash), (0), (1908845755));
					((Animator)(((Btn_TapBase)(this)).u_ComBtn_DataAnimator)).Update((1913848805));
					return;
				case 1:
					((Animator)(((Btn_TapBase)(this)).u_ComBtn_DataAnimator)).Play((AnimNormalHash), (0), (1913848805));
					return;
				}
			}
		}

		protected override void OnEventPressAction()
		{
			((ETTask)(_func(this))).Coroutine();
		}
	}
}
