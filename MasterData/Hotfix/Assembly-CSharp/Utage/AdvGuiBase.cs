using System;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

public class AdvGuiBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public Action onComplete;

		public _003C_003Ec__DisplayClass34_0()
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

		internal void _003CFadeOut_003Eb__0(Timer x)
		{
			if (onComplete != null)
			{
				onComplete();
			}
		}
	}

	private RectTransform rectTransform;

	private Canvas canvas;

	private RectTransform canvasRectTransform;

	private Timer timer;

	protected byte[] defaultData;

	private const int Version = 0;

	public string Name => Target.name;

	public GameObject Target { get; private set; }

	public RectTransform RectTransform
	{
		get
		{
			if (rectTransform == null)
			{
				rectTransform = Target.transform as RectTransform;
			}
			return rectTransform;
		}
	}

	public Canvas Canvas => LHNGKALMHLN.NBJJBMGDNPL(Target, ref canvas);

	public RectTransform CanvasRectTransform
	{
		get
		{
			if (canvasRectTransform == null)
			{
				canvasRectTransform = Canvas.transform as RectTransform;
			}
			return canvasRectTransform;
		}
	}

	public Timer Timer
	{
		get
		{
			if (timer == null)
			{
				timer = Target.AddComponent<Timer>();
			}
			return timer;
		}
		private set
		{
			timer = value;
		}
	}

	public bool HasChanged { get; private set; }

	public AdvGuiBase(GameObject target)
	{
		Target = target;
		HasChanged = true;
		defaultData = ToBuffer();
		HasChanged = false;
	}

	public virtual byte[] ToBuffer()
	{
		return BinaryUtil.BinaryWrite(Write);
	}

	public virtual void ReadBuffer(byte[] buffer)
	{
		BinaryUtil.BinaryRead(buffer, Read);
	}

	protected virtual void Write(BinaryWriter writer)
	{
		writer.Write(0);
		writer.Write(HasChanged);
		if (HasChanged)
		{
			WriteChanged(writer);
		}
	}

	protected virtual void WriteChanged(BinaryWriter writer)
	{
		writer.Write(Target.activeSelf);
		writer.FEKDJHCCJDG(RectTransform);
	}

	protected virtual void Read(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num >= 0)
		{
			bool flag = reader.ReadBoolean();
			if (flag)
			{
				HasChanged = flag;
				ReadChanged(reader);
			}
			else
			{
				Reset();
			}
			return;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
	}

	protected virtual void ReadChanged(BinaryReader reader)
	{
		Target.SetActive(reader.ReadBoolean());
		reader.NGNABNNGOAK(RectTransform);
	}

	internal virtual void Reset()
	{
		if (HasChanged)
		{
			ReadBuffer(defaultData);
			HasChanged = false;
			Graphic component = Target.GetComponent<Graphic>();
			if (component != null)
			{
				component.CrossFadeAlpha(1f, 0f, ignoreTimeScale: false);
			}
		}
	}

	public virtual void SetActive(bool isActive)
	{
		HasChanged = true;
		Target.SetActive(isActive);
	}

	public virtual void FadeOut(float time, Action onComplete)
	{
		_003C_003Ec__DisplayClass34_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass34_0();
		CS_0024_003C_003E8__locals3.onComplete = onComplete;
		HasChanged = true;
		Graphic component = Target.GetComponent<Graphic>();
		if (component != null)
		{
			component.CrossFadeAlpha(0f, time, ignoreTimeScale: false);
		}
		Timer.StartTimer(0f, Timer.Unscaled, null, null, (Timer x) =>
		{
			if (CS_0024_003C_003E8__locals3.onComplete != null)
			{
				CS_0024_003C_003E8__locals3.onComplete();
			}
		}, time);
	}

	public virtual void SetPosition(float? x, float? y)
	{
		HasChanged = true;
		Vector3 position = CanvasRectTransform.InverseTransformPoint(RectTransform.position);
		if (x.HasValue)
		{
			position.x = x.Value;
		}
		if (y.HasValue)
		{
			position.y = y.Value;
		}
		position = CanvasRectTransform.TransformPoint(position);
		RectTransform.position = position;
	}

	internal virtual void SetSize(float? x, float? y)
	{
		HasChanged = true;
		if (x.HasValue)
		{
			RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, x.Value);
		}
		if (y.HasValue)
		{
			RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, y.Value);
		}
	}
}
