namespace VGame.FunctionView
{
	public abstract class GuidedInteractionCompBase : MonoBehaviour
	{
		public int CompId;

		public string CompName;

		public int TextId;

		public string Text;

		public TextMeshProUGUI TextComp;

		public Animator Animator;

		protected virtual void Start()
		{
						goto __obf_state_222_default;
			__obf_state_222_default:
				if ((UnityEngine.Object)(Animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_222_2;
				}
				goto IL_0085;
			__obf_state_222_2:
				((Animator)(Animator)).Play((Animator.StringToHash((string)("Show"))), (0), (1913848805));
				((Animator)(Animator)).Update((1913848805));
				goto IL_0085;
			__obf_state_222_0:
				{
					((GuidedInteractionCompBase)(this)).RefreshText();
					return;
				}
			IL_0085:
				goto __obf_state_222_0;


		}

		public virtual void OnInteraction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (CompId == 0)
					{
						return;
					}
					break;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((485846617), (-509936297))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((Evt_GuidedInteractionOnTrigger)(new Evt_GuidedInteractionOnTrigger
					{
						TriggerCompId = CompId
					}));
					return;
				}
				num = 0;
			}
		}

		public void RefreshText()
		{
			int num = 1;
			cfg.common.Text value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((TbText)(((Tables)(CfgManager.tables)).TbText)).DataMap.TryGetValue(TextId, out value) ? 3 : 0);
					continue;
				case 3:
					Text = ((cfg.common.Text)(value)).Zh;
					((TMP_Text)(TextComp)).SetText((string)(((cfg.common.Text)(value)).Zh), (((byte)(1))) != 0);
					return;
				case 0:
					Text = string.Empty;
					((TMP_Text)(TextComp)).SetText((string)(string.Empty), (((byte)(1))) != 0);
					return;
				}
				if (!(UnityEngine.Object)(TextComp) == (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public virtual void NotifyAnimStateOver(AnimatorStateInfo stateInfo)
		{
		}
	}
}
