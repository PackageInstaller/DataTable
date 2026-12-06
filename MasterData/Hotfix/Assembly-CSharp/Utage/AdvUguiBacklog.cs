using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvUguiBacklog")]
[RequireComponent(typeof(Button))]
public class AdvUguiBacklog : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public AdvUguiBacklog _003C_003E4__this;

		public AdvBacklog data;

		public _003C_003Ec__DisplayClass18_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CInit_003Eb__1(UguiNovelTextHitArea x)
		{
			_003C_003E4__this.OnClickHitArea(x, _003C_003E4__this.OnClicked);
		}

		internal void _003CInit_003Eb__0()
		{
			_003C_003E4__this.OnClicked(data.MainVoiceFileName);
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoPlayVoice_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string voiceFileName;

		public AdvUguiBacklog _003C_003E4__this;

		public string characterLabel;

		private AssetFile _003Cfile_003E5__2;

		private SoundManager _003Cmanager_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: ldarg 1 (out-of-bounds)*/;
				/*Error near IL_0003: Invalid branch target*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: ldarg 1 (out-of-bounds)*/;
				/*Error near IL_0003: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public _003CCoPlayVoice_003Ed__22(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AdvUguiBacklog advUguiBacklog = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cfile_003E5__2 = AssetFileManager.Load(voiceFileName, advUguiBacklog);
				if (_003Cfile_003E5__2 == null)
				{
					UnityEngine.Debug.LogError("Backlog voiceFile is NULL");
					return false;
				}
				goto IL_006a;
			case 1:
				_003C_003E1__state = -1;
				goto IL_006a;
			case 2:
				_003C_003E1__state = -1;
				goto IL_00e5;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_00e5;
				}
				IL_00e5:
				if ((_003Cmanager_003E5__3.IsPreparingVoice(advUguiBacklog.Data.FindCharacerLabel(advUguiBacklog.Data.MainVoiceFileName)) || _003Cmanager_003E5__3.IsPlayingVoice()) && advUguiBacklog.voicePlayed)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				break;
				IL_006a:
				if (!_003Cfile_003E5__2.IsLoadEnd)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				_003Cmanager_003E5__3 = SoundManager.GetInstance();
				if ((bool)_003Cmanager_003E5__3)
				{
					_003Cmanager_003E5__3.PlayVoice(characterLabel, _003Cfile_003E5__2);
					_003C_003E2__current = new WaitForEndOfFrame();
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			advUguiBacklog.SoundAnimator.SetBool("Play", value: false);
			_003Cfile_003E5__2.Unuse(advUguiBacklog);
			return false;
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

	protected Tween tween;

	public UguiNovelText text;

	public Text characterName;

	public GameObject soundIcon;

	public GameObject nameMask;

	public GameObject imgBg;

	protected Button button;

	protected Animator soundAnimator;

	public GameObject SelectionTag;

	public bool isMultiTextInPage;

	protected AdvBacklog data;

	protected bool voicePlayed;

	public Button Button
	{
		get
		{
			GameObject gameObject = soundIcon;
			if ((object)gameObject == null)
			{
				return null;
			}
			return LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref button);
		}
	}

	public Animator SoundAnimator
	{
		get
		{
			GameObject gameObject = soundIcon;
			if ((object)gameObject == null)
			{
				return null;
			}
			return LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref soundAnimator);
		}
	}

	public AdvBacklog Data => data;

	public virtual void Init(AdvBacklog data)
	{
		_003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals20 = new _003C_003Ec__DisplayClass18_0();
		CS_0024_003C_003E8__locals20._003C_003E4__this = this;
		CS_0024_003C_003E8__locals20.data = data;
		this.data = CS_0024_003C_003E8__locals20.data;
		if (isMultiTextInPage)
		{
			float height = text.rectTransform.rect.height;
			text.text = CS_0024_003C_003E8__locals20.data.Text;
			float preferredHeight = text.preferredHeight;
			(text.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
			float height2 = (transform as RectTransform).rect.height;
			float num = text.transform.lossyScale.y / transform.lossyScale.y;
			height2 += (preferredHeight - height) * num;
			(transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height2);
		}
		else if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
		{
			text.text = CS_0024_003C_003E8__locals20.data.Text.Replace(AdvEngine.NameStrForReplace, Singleton<AccountNetCmdHandler>.Instance.GetName()).Replace("|", "\n");
		}
		else
		{
			text.text = CS_0024_003C_003E8__locals20.data.Text.Replace(AdvEngine.NameStrForReplace, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE).Replace("|", "\n");
		}
		characterName.text = CS_0024_003C_003E8__locals20.data.MainCharacterNameText;
		if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
		{
			characterName.text = CS_0024_003C_003E8__locals20.data.MainCharacterNameText.Replace("{}", Singleton<AccountNetCmdHandler>.Instance.GetName());
		}
		else
		{
			characterName.text = CS_0024_003C_003E8__locals20.data.MainCharacterNameText.Replace("{}", LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE);
		}
		nameMask.gameObject.SetActive(CS_0024_003C_003E8__locals20.data.MainCharacterNameText.Equals(EGEKMMDHLGO.BHOLBPINDDN));
		characterName.gameObject.SetActive(!CS_0024_003C_003E8__locals20.data.MainCharacterNameText.Equals(EGEKMMDHLGO.BHOLBPINDDN));
		if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals20.data.MainCharacterNameText) || CS_0024_003C_003E8__locals20.data.MainCharacterNameText.Equals(EGEKMMDHLGO.BHOLBPINDDN))
		{
			imgBg.SetActive(value: false);
		}
		else
		{
			imgBg.SetActive(value: true);
		}
		int countVoice = CS_0024_003C_003E8__locals20.data.CountVoice;
		if (countVoice <= 0)
		{
			soundIcon.SetActive(value: false);
			Button.interactable = false;
		}
		else
		{
			soundIcon.SetActive(value: true);
			Button.interactable = true;
			if (countVoice >= 2 || isMultiTextInPage)
			{
				UguiNovelTextEventTrigger uguiNovelTextEventTrigger = LHNGKALMHLN.FPDNHHIDDEA<UguiNovelTextEventTrigger>(text.gameObject);
				uguiNovelTextEventTrigger.OnClick = new OnClickLinkEvent();
				uguiNovelTextEventTrigger.OnClick.AddListener((UguiNovelTextHitArea x) =>
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.OnClickHitArea(x, CS_0024_003C_003E8__locals20._003C_003E4__this.OnClicked);
				});
			}
			else
			{
				Button.onClick = new Button.ButtonClickedEvent();
				Button.onClick.AddListener(() =>
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.OnClicked(CS_0024_003C_003E8__locals20.data.MainVoiceFileName);
				});
			}
		}
		SelectionTag?.SetActive(CS_0024_003C_003E8__locals20.data.SelectionTag);
		if (CS_0024_003C_003E8__locals20.data.NeedAni)
		{
			TypingEffect();
		}
	}

	protected virtual void TypingEffect()
	{
		text.text = "";
		tween = text.DOText(data.Text, 2.5f).SetLoops(-1).SetEase(Ease.Linear)
			.SetAutoKill(autoKillOnCompletion: true);
	}

	protected virtual void OnClickHitArea(UguiNovelTextHitArea hitGroup, Action<string> OnClicked)
	{
		if (hitGroup.HitEventType == CharData.HitEventType.Sound)
		{
			OnClicked(hitGroup.Arg);
		}
	}

	protected virtual void OnClicked(string voiceFileName)
	{
		if (!string.IsNullOrEmpty(voiceFileName))
		{
			AdvUguiBacklog[] componentsInChildren = transform.parent.GetComponentsInChildren<AdvUguiBacklog>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].StopAnimator();
			}
			voicePlayed = true;
			SoundAnimator.enabled = true;
			SoundAnimator.SetBool("Play", value: true);
			StartCoroutine(CoPlayVoice(voiceFileName, Data.FindCharacerLabel(voiceFileName)));
		}
	}

	[IteratorStateMachine(typeof(_003CCoPlayVoice_003Ed__22))]
	protected virtual IEnumerator CoPlayVoice(string voiceFileName, string characterLabel)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoPlayVoice_003Ed__22(0)
		{
			_003C_003E4__this = this,
			voiceFileName = voiceFileName,
			characterLabel = characterLabel
		};
	}

	public void SetActive(bool active)
	{
		transform.gameObject.SetActive(active);
		if (!active && tween != null)
		{
			tween.Kill();
			tween = null;
		}
	}

	public void StopAnimator()
	{
		voicePlayed = false;
	}

	public void Release()
	{
		if (tween != null)
		{
			tween.Kill();
			tween = null;
		}
		if (voicePlayed)
		{
			SoundManager instance = SoundManager.GetInstance();
			if ((bool)instance)
			{
				instance.StopVoice();
			}
		}
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(transform.gameObject);
	}

	public AdvUguiBacklog()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
