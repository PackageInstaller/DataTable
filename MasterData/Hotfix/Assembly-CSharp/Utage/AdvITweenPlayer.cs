using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/AdvITweenPlayer")]
internal class AdvITweenPlayer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CStopTween_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvITweenPlayer _003C_003E4__this;

		public Action onComplete;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF2*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF2*/;
			}
		}

		[DebuggerHidden]
		public _003CStopTween_003Ed__39(int _003C_003E1__state)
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
			AdvITweenPlayer advITweenPlayer = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				advITweenPlayer.DelayStopTime -= Time.deltaTime;
				break;
			}
			if (advITweenPlayer.DelayStopTime > 0f)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			iTween.OFCHJEBIIKP(advITweenPlayer.gameObject);
			onComplete?.Invoke();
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

	private iTweenData data;

	private Hashtable hashTbl;

	private Action<AdvITweenPlayer> callbackComplete;

	private bool isColorSprite;

	private int count;

	private string tweenName;

	private bool isPlaying;

	private AdvEffectColor target;

	public bool IsEndlessLoop => data.IsEndlessLoop;

	public bool IsPlaying => isPlaying;

	public float DelayStopTime { get; set; }

	private iTween Tween { get; set; }

	public bool IsAddType
	{
		get
		{
			iTweenType type = data.Type;
			if (type == iTweenType.MoveAdd || type == iTweenType.RotateAdd || type == iTweenType.ScaleAdd)
			{
				return true;
			}
			return false;
		}
	}

	public void Init(iTweenData data, bool isUnder2DSpace, float pixelsToUnits, float skipSpeed, bool unscaled, Action<AdvITweenPlayer> callbackComplete)
	{
		this.data = data;
		if (data.Type == iTweenType.Stop)
		{
			return;
		}
		this.callbackComplete = callbackComplete;
		data.ReInit();
		hashTbl = iTween.BICOKLEPKMA(data.MakeHashArray());
		if (iTweenData.IsPostionType(data.Type) && (!isUnder2DSpace || !hashTbl.ContainsKey("islocal") || !(bool)hashTbl.get_Item((object)"islocal")))
		{
			if (hashTbl.ContainsKey("x"))
			{
				hashTbl.set_Item((object)"x", (object)((float)hashTbl.get_Item((object)"x") / pixelsToUnits));
			}
			if (hashTbl.ContainsKey("y"))
			{
				hashTbl.set_Item((object)"y", (object)((float)hashTbl.get_Item((object)"y") / pixelsToUnits));
			}
			if (hashTbl.ContainsKey("z"))
			{
				hashTbl.set_Item((object)"z", (object)((float)hashTbl.get_Item((object)"z") / pixelsToUnits));
			}
		}
		if (skipSpeed > 0f)
		{
			bool flag = hashTbl.ContainsKey("speed");
			if (flag)
			{
				hashTbl.set_Item((object)"speed", (object)((float)hashTbl.get_Item((object)"speed") * skipSpeed));
			}
			if (hashTbl.ContainsKey("time"))
			{
				hashTbl.set_Item((object)"time", (object)((float)hashTbl.get_Item((object)"time") / skipSpeed));
			}
			else if (!flag)
			{
				hashTbl.set_Item((object)"time", (object)(1f / skipSpeed));
			}
		}
		if (data.Type == iTweenType.ColorTo || data.Type == iTweenType.ColorFrom)
		{
			target = gameObject.GetComponent<AdvEffectColor>();
			if (target != null)
			{
				Color tweenColor = target.TweenColor;
				if (data.Type == iTweenType.ColorTo)
				{
					hashTbl.set_Item((object)"from", (object)tweenColor);
					hashTbl.set_Item((object)"to", (object)ParaseTargetColor(hashTbl, tweenColor));
				}
				else if (data.Type == iTweenType.ColorFrom)
				{
					hashTbl.set_Item((object)"from", (object)ParaseTargetColor(hashTbl, tweenColor));
					hashTbl.set_Item((object)"to", (object)tweenColor);
				}
				hashTbl.set_Item((object)"onupdate", (object)"OnColorUpdate");
				isColorSprite = true;
			}
		}
		if (unscaled)
		{
			hashTbl.set_Item((object)"ignoretimescale", (object)true);
		}
		hashTbl.set_Item((object)"oncomplete", (object)"OnCompleteTween");
		hashTbl.set_Item((object)"oncompletetarget", (object)gameObject);
		hashTbl.set_Item((object)"oncompleteparams", (object)this);
		tweenName = GetHashCode().ToString();
		hashTbl.set_Item((object)"name", (object)tweenName);
	}

	public void Play()
	{
		TryStoreOldTween();
		isPlaying = true;
		if (data.Type == iTweenType.Stop)
		{
			iTween.OFCHJEBIIKP(gameObject);
			return;
		}
		iTween[] components = GetComponents<iTween>();
		PlaySub();
		if (!IsPlaying)
		{
			return;
		}
		iTween[] components2 = GetComponents<iTween>();
		Tween = null;
		iTween[] array = components2;
		foreach (iTween iTween2 in array)
		{
			bool flag = false;
			iTween[] array2 = components;
			for (int j = 0; j < array2.Length; j++)
			{
				if (array2[j] == iTween2)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				Tween = iTween2;
				break;
			}
		}
		if (Tween == null)
		{
			UnityEngine.Debug.LogError("Tween is missing");
		}
		TrySetImmediately();
	}

	private void PlaySub()
	{
		if (isColorSprite)
		{
			iTween.LDFJJIPLCKM(gameObject, hashTbl);
			return;
		}
		switch (data.Type)
		{
		case iTweenType.ColorFrom:
			iTween.NBLAOFJLOHB(gameObject, hashTbl);
			return;
		case iTweenType.ColorTo:
			iTween.BKGCAIKFCGC(gameObject, hashTbl);
			return;
		case iTweenType.MoveAdd:
			iTween.APNAEEGMPPN(gameObject, hashTbl);
			return;
		case iTweenType.MoveBy:
			iTween.OKEGCKNFLDL(gameObject, hashTbl);
			return;
		case iTweenType.MoveFrom:
			iTween.BHMDCJKMCID(gameObject, hashTbl);
			return;
		case iTweenType.MoveTo:
			iTween.PDPOEGBNICF(gameObject, hashTbl);
			return;
		case iTweenType.PunchPosition:
			iTween.BEBCNIHBEPL(gameObject, hashTbl);
			return;
		case iTweenType.PunchRotation:
			iTween.JFFCBHDCKLD(gameObject, hashTbl);
			return;
		case iTweenType.PunchScale:
			iTween.EAMMPLHCNFJ(gameObject, hashTbl);
			return;
		case iTweenType.RotateAdd:
			iTween.BMPODDNDPLO(gameObject, hashTbl);
			return;
		case iTweenType.RotateBy:
			iTween.BMIHCKMIAML(gameObject, hashTbl);
			return;
		case iTweenType.RotateFrom:
			iTween.ELCDEPEFDPN(gameObject, hashTbl);
			return;
		case iTweenType.RotateTo:
			iTween.BPDALEJBNMO(gameObject, hashTbl);
			return;
		case iTweenType.ScaleAdd:
			iTween.LICIFBEJFGK(gameObject, hashTbl);
			return;
		case iTweenType.ScaleBy:
			iTween.JJKMFIINDLH(gameObject, hashTbl);
			return;
		case iTweenType.ScaleFrom:
			iTween.IIMKGCHOMAI(gameObject, hashTbl);
			return;
		case iTweenType.ScaleTo:
			iTween.OGBKKGKEIDO(gameObject, hashTbl);
			return;
		case iTweenType.ShakePosition:
			iTween.CMKCGCJMCGK(gameObject, hashTbl);
			return;
		case iTweenType.ShakeRotation:
			iTween.OENNGJFHFEG(gameObject, hashTbl);
			return;
		case iTweenType.ShakeScale:
			iTween.LAPHHJKFLJH(gameObject, hashTbl);
			return;
		}
		isPlaying = false;
		UnityEngine.Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownType, data.Type.ToString()));
	}

	private bool TrySetImmediately()
	{
		if (Tween == null)
		{
			return false;
		}
		if (data.Loop != iTween.MNHKIPIEMKF.none)
		{
			return false;
		}
		object obj = hashTbl.get_Item((object)"time");
		if (obj == null)
		{
			return false;
		}
		if ((float)obj > 0f)
		{
			return false;
		}
		object obj2 = hashTbl.get_Item((object)"delay");
		if (obj2 != null && (float)obj2 > 0f)
		{
			return false;
		}
		Tween.time = 0f;
		Tween.SendMessage("Start");
		Tween.SendMessage("Update");
		Tween.SendMessage("Update");
		return true;
	}

	private void Update()
	{
		if (isPlaying && Tween == null)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private bool TryStoreOldTween()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private Color ParaseTargetColor(Hashtable hashTbl, Color color)
	{
		if (hashTbl.Contains("color"))
		{
			color = (Color)hashTbl.get_Item((object)"color");
		}
		else
		{
			if (hashTbl.Contains("r"))
			{
				color.r = (float)hashTbl.get_Item((object)"r");
			}
			if (hashTbl.Contains("g"))
			{
				color.g = (float)hashTbl.get_Item((object)"g");
			}
			if (hashTbl.Contains("b"))
			{
				color.b = (float)hashTbl.get_Item((object)"b");
			}
			if (hashTbl.Contains("a"))
			{
				color.a = (float)hashTbl.get_Item((object)"a");
			}
		}
		if (hashTbl.Contains("alpha"))
		{
			color.a = (float)hashTbl.get_Item((object)"alpha");
		}
		return color;
	}

	public void Cancel()
	{
		iTween.CFLOCANHBAK(gameObject, tweenName);
		isPlaying = false;
		UnityEngine.Object.Destroy(this);
	}

	private void OnDestroy()
	{
		if (callbackComplete != null)
		{
			callbackComplete(this);
		}
		callbackComplete = null;
	}

	private void OnCompleteTween(AdvITweenPlayer arg)
	{
		if (!(arg != this))
		{
			count++;
			if (count >= data.LoopCount && !IsEndlessLoop)
			{
				Cancel();
			}
		}
	}

	private void OnColorUpdate(Color color)
	{
		if (target != null)
		{
			target.TweenColor = color;
		}
	}

	public void Write(BinaryWriter writer)
	{
		data.Write(writer);
	}

	public void Read(BinaryReader reader, bool isUnder2DSpace, float pixelsToUnits, bool unscaled)
	{
		iTweenData iTweenData2 = new iTweenData(reader);
		Init(iTweenData2, isUnder2DSpace, pixelsToUnits, 1f, unscaled, null);
	}

	internal static void WriteSaveData(BinaryWriter writer, GameObject go)
	{
		AdvITweenPlayer[] components = go.GetComponents<AdvITweenPlayer>();
		int num = 0;
		AdvITweenPlayer[] array = components;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].IsEndlessLoop)
			{
				num++;
			}
		}
		writer.Write(num);
		array = components;
		foreach (AdvITweenPlayer advITweenPlayer in array)
		{
			if (advITweenPlayer.IsEndlessLoop)
			{
				advITweenPlayer.Write(writer);
			}
		}
	}

	internal static void ReadSaveData(BinaryReader reader, GameObject go, bool isUnder2DSpace, float pixelsToUnits, bool unscaled)
	{
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			go.AddComponent<AdvITweenPlayer>().Read(reader, isUnder2DSpace, pixelsToUnits, unscaled);
		}
	}

	public void SkipToEnd()
	{
		iTween[] components = GetComponents<iTween>();
		foreach (iTween iTween2 in components)
		{
			if (!Mathf.Approximately(iTween2.time, 0f))
			{
				iTween2.delay = 0f;
				iTween2.time = 0f;
				iTween2.StopCoroutine("FDHIGFDEBHH");
				Tween.SendMessage("Start");
				Tween.SendMessage("Update");
				Tween.SendMessage("Update");
			}
		}
	}

	public void DelayStop(float delay, Action onComplete)
	{
		DelayStopTime = delay;
		StartCoroutine(StopTween(onComplete));
	}

	[IteratorStateMachine(typeof(_003CStopTween_003Ed__39))]
	private IEnumerator StopTween(Action onComplete)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CStopTween_003Ed__39(0)
		{
			_003C_003E4__this = this,
			onComplete = onComplete
		};
	}

	public void SkipDelayStop()
	{
		DelayStopTime = 0f;
	}

	public AdvITweenPlayer()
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
