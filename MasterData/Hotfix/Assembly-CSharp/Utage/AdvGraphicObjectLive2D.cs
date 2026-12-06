using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Framework;
using Live2D.Cubism.Framework.Expression;
using Live2D.Cubism.Framework.Motion;
using Live2D.Cubism.Rendering;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/Live2D")]
internal class AdvGraphicObjectLive2D : MonoBehaviour, IAdvGraphicObjectCustom, IAdvGraphicObjectCustomCommand
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public AdvGraphicObjectLive2D _003C_003E4__this;

		public PatternData currentData;

		public Action onComplete;

		public _003C_003Ec__DisplayClass49_0()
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

		internal void _003CStartPatternAnimation_003Eb__1(Timer x)
		{
			if (_003C_003E4__this.patternDatas == null)
			{
				return;
			}
			for (int num = _003C_003E4__this.patternDatas.Count - 1; num >= 0; num--)
			{
				PatternData patternData = _003C_003E4__this.patternDatas.get_Item(num);
				if (x.Time >= patternData.Time)
				{
					if (currentData != patternData)
					{
						_003C_003E4__this.SetExpression(patternData);
						currentData = patternData;
					}
					break;
				}
			}
		}

		internal void _003CStartPatternAnimation_003Eb__2(Timer x)
		{
			_003C_003E4__this.SetExpression(_003C_003E4__this.lastPatternData);
			if (onComplete != null)
			{
				onComplete();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass50_0
	{
		public AdvGraphicObjectLive2D _003C_003E4__this;

		public PatternData data;

		public _003C_003Ec__DisplayClass50_0()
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

		internal bool _003CSetExpression_003Eb__0(AdvCharacterSettingData item)
		{
			if (item == null)
			{
				return false;
			}
			if (item.Name.Equals(_003C_003E4__this.AdvObj.ParentObject.gameObject.name))
			{
				return item.Pattern.Equals(data.Pattern);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public string animationStateName;

		public _003C_003Ec__DisplayClass51_0()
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

		internal bool _003CPlayAnimation_003Eb__0(AnimationData d)
		{
			return d.name == animationStateName;
		}
	}

	private static float EyeBlinkDelay = 1.5f;

	[SerializeField]
	private AdvEngine engine;

	public static readonly char PatterSplitChar = '|';

	private float eyeBlinkDelayTimer;

	private AdvGraphicObjectCustom advObj;

	private CubismRenderController renderController;

	private Live2DLipSynch lipSynch;

	private CubismAutoEyeBlinkInput eyeBlink;

	private CubismExpressionController expressionController;

	private CubismEyeBlinkController eyeBlinkController;

	private CubismUpdateController updateController;

	private CubismMotionController motionController;

	private Live2DMotions live2DMotions;

	private Timer timer;

	private AdvCharacterSettingData firstGraphicInfo;

	private List<PatternData> patternDatas;

	private PatternData lastPatternData;

	public AdvEngine Engine => engine ?? (engine = UnityEngine.Object.FindObjectOfType<AdvEngine>());

	private AdvGraphicObjectCustom AdvObj
	{
		get
		{
			if (advObj == null)
			{
				advObj = GetComponentInParent<AdvGraphicObjectCustom>();
			}
			return advObj;
		}
	}

	private CubismRenderController RenderController => LHNGKALMHLN.MCJFCCOOKJM(this, ref renderController);

	public Live2DLipSynch LipSynch => LHNGKALMHLN.MCJFCCOOKJM(this, ref lipSynch);

	public CubismAutoEyeBlinkInput EyeBlink => LHNGKALMHLN.MCJFCCOOKJM(this, ref eyeBlink);

	public CubismExpressionController ExpressionController => LHNGKALMHLN.MCJFCCOOKJM(this, ref expressionController);

	public CubismEyeBlinkController EyeBlinkController => LHNGKALMHLN.MCJFCCOOKJM(this, ref eyeBlinkController);

	private CubismUpdateController UpdateController => LHNGKALMHLN.MCJFCCOOKJM(this, ref updateController);

	public CubismMotionController MotionController
	{
		get
		{
			if (motionController == null)
			{
				motionController = LHNGKALMHLN.MCJFCCOOKJM(this, ref motionController);
			}
			return motionController;
		}
	}

	public Live2DMotions Live2DMotions
	{
		get
		{
			if (live2DMotions == null)
			{
				live2DMotions = LHNGKALMHLN.MCJFCCOOKJM(this, ref live2DMotions);
			}
			return live2DMotions;
		}
	}

	public Timer Timer
	{
		get
		{
			if (timer == null)
			{
				timer = gameObject.AddComponent<Timer>();
			}
			return timer;
		}
		private set
		{
			timer = value;
		}
	}

	public AdvCharacterSettingData FirstGraphicInfo
	{
		get
		{
			if (firstGraphicInfo == null)
			{
				firstGraphicInfo = Engine.DataManager.SettingDataManager.CharacterSetting.List.FirstOrDefault((AdvCharacterSettingData item) => item.Name.Equals(AdvObj.ParentObject.gameObject.name));
			}
			return firstGraphicInfo;
		}
	}

	private void Update()
	{
		eyeBlinkDelayTimer += engine.Time.DeltaTime;
		if (eyeBlinkDelayTimer >= EyeBlinkDelay && EyeBlinkController != null && !EyeBlinkController.enabled)
		{
			EyeBlinkController.enabled = true;
		}
	}

	public void ChangeResourceOnDrawSub(AdvGraphicInfo graphic)
	{
		RenderController.GGGMNGFNPJH = AdvObj.Layer.SettingData.Order;
		SetLipSynch(graphic.LipSynchData);
		SetEyeBlinkSync(graphic.EyeBlinkData);
	}

	protected void SetLipSynch(AdvLipSynchData data)
	{
		if (LipSynch == null)
		{
			return;
		}
		if (data == null)
		{
			if (LipSynch.IsPlaying)
			{
				LipSynch.Cancel();
			}
			return;
		}
		LipSynch.Audio.Gain = data.ScaleVoiceVolume;
		if (LipSynch.Type == data.Type)
		{
			if (!LipSynch.IsPlaying)
			{
				LipSynch.Play();
			}
		}
		else
		{
			LipSynch.Type = data.Type;
			LipSynch.Play();
		}
	}

	protected void SetEyeBlinkSync(AdvEyeBlinkData data)
	{
		if (data != null)
		{
			_ = EyeBlinkController != null;
			EyeBlink.Mean = data.IntervalMin;
			EyeBlink.MaximumDeviation = data.IntervalMax;
			EyeBlink.Timescale = data.RandomDoubleEyeBlink;
		}
		else if (EyeBlinkController != null)
		{
			EyeBlinkController.enabled = false;
		}
	}

	public void OnEffectColorsChange(AdvEffectColor color)
	{
		RenderController.Opacity = color.MulColor.a;
	}

	private void Start()
	{
		if (!(LipSynch != null) || !(Engine != null))
		{
			return;
		}
		AdvGraphicObjectCustom componentInParent = GetComponentInParent<AdvGraphicObjectCustom>();
		if (!(componentInParent != null))
		{
			return;
		}
		eyeBlinkDelayTimer = 0f;
		LipSynch.CharacterLabel = componentInParent.ParentObject.gameObject.name;
		LipSynch.OnCheckTextLipSync.AddListener((LipSynchBase x) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0004: Stack underflow*/>> /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xEB*/;
		});
		EyeBlinkController.enabled = false;
	}

	public void SetCommandArg(AdvCommand command, Action onComplete)
	{
		string text = AdvCharacterInfo.ParsePatternOnly(command);
		float delay = command.ParseCellOptional(AdvColumnName.Arg7, 0f);
		if (patternDatas != null)
		{
			patternDatas.Clear();
		}
		if (text.Contains(PatterSplitChar))
		{
			string[] array = text.Split(PatterSplitChar);
			patternDatas = new List<PatternData>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				if (string.IsNullOrEmpty(array[i]))
				{
					if (i == array.Length - 1)
					{
						lastPatternData = patternDatas.OEAKDHDOBMI();
					}
					continue;
				}
				string[] array2 = array[i].Split(',');
				if (i != array.Length - 1)
				{
					if (array2.Length > 1)
					{
						patternDatas.Add(new PatternData(array2[0], float.Parse(array2[1])));
					}
					else
					{
						patternDatas.Add(new PatternData(array2[0], 0f));
					}
				}
				else if (array2.Length > 1)
				{
					lastPatternData = new PatternData(array2[0], float.Parse(array2[1]));
				}
				else
				{
					lastPatternData = new PatternData(text, 0.01f);
				}
			}
			StartPatternAnimation(delay, onComplete);
		}
		else
		{
			if (text.Contains(','))
			{
				string[] array3 = text.Split(',');
				lastPatternData = new PatternData(array3[0], float.Parse(array3[1]));
			}
			else
			{
				lastPatternData = new PatternData(text, 0.01f);
			}
			StartPatternAnimation(delay, onComplete);
		}
	}

	public void StartPatternAnimation(float delay, Action onComplete)
	{
		_003C_003Ec__DisplayClass49_0 CS_0024_003C_003E8__locals14 = new _003C_003Ec__DisplayClass49_0();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.onComplete = onComplete;
		CS_0024_003C_003E8__locals14.currentData = null;
		if (patternDatas != null && patternDatas.Count > 0 && patternDatas.get_Item(0).Time == 0f)
		{
			SetExpression(patternDatas.get_Item(0));
			CS_0024_003C_003E8__locals14.currentData = patternDatas.get_Item(0);
		}
		Timer.StartTimer(Engine.Page.ToSkippedTime(lastPatternData.Time), Timer.Unscaled, (Timer x) =>
		{
		}, (Timer x) =>
		{
			if (CS_0024_003C_003E8__locals14._003C_003E4__this.patternDatas != null)
			{
				for (int num = CS_0024_003C_003E8__locals14._003C_003E4__this.patternDatas.Count - 1; num >= 0; num--)
				{
					PatternData patternData = CS_0024_003C_003E8__locals14._003C_003E4__this.patternDatas.get_Item(num);
					if (x.Time >= patternData.Time)
					{
						if (CS_0024_003C_003E8__locals14.currentData != patternData)
						{
							CS_0024_003C_003E8__locals14._003C_003E4__this.SetExpression(patternData);
							CS_0024_003C_003E8__locals14.currentData = patternData;
						}
						break;
					}
				}
			}
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.SetExpression(CS_0024_003C_003E8__locals14._003C_003E4__this.lastPatternData);
			if (CS_0024_003C_003E8__locals14.onComplete != null)
			{
				CS_0024_003C_003E8__locals14.onComplete();
			}
		}, delay);
	}

	private void SetExpression(PatternData data)
	{
		_003C_003Ec__DisplayClass50_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass50_0();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.data = data;
		int currentExpressionIndex = 0;
		AdvGraphicInfo advGraphicInfo;
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals7.data.Pattern))
		{
			currentExpressionIndex = Engine.DataManager.SettingDataManager.CharacterSetting.List.FindIndex((AdvCharacterSettingData item) =>
			{
				if (item == null)
				{
					return false;
				}
				return item.Name.Equals(CS_0024_003C_003E8__locals7._003C_003E4__this.AdvObj.ParentObject.gameObject.name) && item.Pattern.Equals(CS_0024_003C_003E8__locals7.data.Pattern);
			}) - Engine.DataManager.SettingDataManager.CharacterSetting.List.IndexOf(FirstGraphicInfo);
			AdvGraphicInfoList advGraphicInfoList = Engine.DataManager.SettingDataManager.CharacterSetting.KeyToGraphicInfo(AdvCharacterSetting.ToDataKey(AdvObj.ParentObject.gameObject.name, CS_0024_003C_003E8__locals7.data.Pattern));
			advGraphicInfo = ((advGraphicInfoList == null) ? FirstGraphicInfo.Graphic.Main : advGraphicInfoList.Main);
		}
		else
		{
			advGraphicInfo = FirstGraphicInfo.Graphic.Main;
		}
		ExpressionController.enabled = true;
		ExpressionController.CurrentExpressionIndex = currentExpressionIndex;
		if (CS_0024_003C_003E8__locals7.data.Time == 0f)
		{
			ExpressionController.IFEOEGOLKAI(GJJLGOCDMBK: true);
			ExpressionController.EJMBEPBDDBH().CFLKNLHFMAK();
			ExpressionController.EJMBEPBDDBH().CFLKNLHFMAK();
		}
		LipSynch.RefreshLastMouthOpen();
		SetLipSynch(advGraphicInfo.LipSynchData);
		SetEyeBlinkSync(advGraphicInfo.EyeBlinkData);
	}

	public void PlayAnimation(string animationStateName)
	{
		_003C_003Ec__DisplayClass51_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass51_0();
		CS_0024_003C_003E8__locals2.animationStateName = animationStateName;
		if (Live2DMotions != null)
		{
			AnimationData animationData = Live2DMotions.animationData.FirstOrDefault((AnimationData d) => d.name == CS_0024_003C_003E8__locals2.animationStateName);
			if (animationData != null && MotionController != null)
			{
				MotionController.AOGJLPCPFGJ();
				MotionController.GGDJNBLADFD(animationData.clip, 0, 3, ABIFNFEAIOP: false);
			}
		}
	}

	public AdvGraphicObjectLive2D()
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
