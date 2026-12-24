namespace Slate.ActionClips
{
	[Name("情绪动作配置")]
	[Attachable(new System.Type[] { typeof(CAnimEmoTransTrack) })]
	[Category("C类编辑器")]
	public class CAnimEmoTransClip : BaseDialogueActorActionClip<CAnimEmoTransClipParams>
	{
		private GameObject performer;

		private CharacterPerformMaster master;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override string info
		{
			get
			{
				int num = 2;
				CEditorSentiment cEditorSentiment = default;
				TbCEditorSentiment tbCEditorSentiment = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CEditorSentiment)(cEditorSentiment)).Detail.ToString();
					case 0:
						cEditorSentiment = ((TbCEditorSentiment)(tbCEditorSentiment)).GetOrDefault((((BaseDialogueActorActionClip<CAnimEmoTransClipParams>)(this)).GetCfg().emo));
						if (cEditorSentiment != null)
						{
							num = 1;
							continue;
						}
						break;
					default:
						tbCEditorSentiment = ((Tables)(CfgManager.tables)).TbCEditorSentiment;
						if (tbCEditorSentiment != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
				return "情绪片段";
			}
		}

		protected override void OnEnter()
		{
			performer = ((Slate.ActionClip)(this)).GetActor();
			master = ((GameObject)(performer)).GetComponent<CharacterPerformMaster>();
		}

		protected override void OnUpdate(float time, float previousTime)
		{
						goto __obf_state_614_default;
			__obf_state_614_1:
				if (((BaseDialogueActorActionClip<CAnimEmoTransClipParams>)(this)).GetCfg().emo >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_614_2;
				}
				return;
			__obf_state_614_3:
				if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_614_1;
				}
				return;
			__obf_state_614_default:
				if ((UnityEngine.Object)(master) != (UnityEngine.Object)(null))
				{
					goto __obf_state_614_3;
				}
				return;
			__obf_state_614_2:
				((CharacterPerformMaster)(master)).currentEmo = (((BaseDialogueActorActionClip<CAnimEmoTransClipParams>)(this)).GetCfg().emo);
				return;


		}

		protected override void OnExit()
		{
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
		}
	}
}
