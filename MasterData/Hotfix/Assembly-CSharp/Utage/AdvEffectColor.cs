using System.IO;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/AdvEffectColor")]
public class AdvEffectColor : MonoBehaviour
{
	[SerializeField]
	private Color animationColor = Color.white;

	[SerializeField]
	private Color tweenColor = Color.white;

	[SerializeField]
	private Color scriptColor = Color.white;

	[SerializeField]
	private Color customColor = Color.white;

	[SerializeField]
	private Color custom2Color = Color.white;

	[SerializeField]
	private float fadeAlpha = 1f;

	public EventEffectColor OnValueChanged = new EventEffectColor();

	private Color lastColor = Color.white;

	private const int Version = 0;

	public Color AnimationColor
	{
		get
		{
			return animationColor;
		}
		set
		{
			animationColor = value;
			ChangedValue();
		}
	}

	public Color TweenColor
	{
		get
		{
			return tweenColor;
		}
		set
		{
			tweenColor = value;
			ChangedValue();
		}
	}

	public Color ScriptColor
	{
		get
		{
			return scriptColor;
		}
		set
		{
			scriptColor = value;
			ChangedValue();
		}
	}

	public Color CustomColor
	{
		get
		{
			return customColor;
		}
		set
		{
			customColor = value;
			ChangedValue();
		}
	}

	public Color Custom2Color
	{
		get
		{
			return custom2Color;
		}
		set
		{
			custom2Color = value;
			ChangedValue();
		}
	}

	public float FadeAlpha
	{
		get
		{
			return fadeAlpha;
		}
		set
		{
			fadeAlpha = value;
			ChangedValue();
		}
	}

	public Color MulColor
	{
		get
		{
			Color result = AnimationColor * TweenColor * ScriptColor * CustomColor * Custom2Color;
			result.a *= FadeAlpha;
			return result;
		}
	}

	private void OnValidate()
	{
		ChangedValue();
	}

	private void ChangedValue()
	{
		Color mulColor = MulColor;
		OnValueChanged.Invoke(this);
		lastColor = mulColor;
	}

	private void Update()
	{
		if (lastColor != MulColor)
		{
			ChangedValue();
		}
	}

	public void Write(BinaryWriter writer)
	{
		writer.Write(0);
		writer.KKOFLOEDLCF(AnimationColor);
		writer.KKOFLOEDLCF(TweenColor);
		writer.KKOFLOEDLCF(ScriptColor);
		writer.KKOFLOEDLCF(CustomColor);
		writer.Write(FadeAlpha);
	}

	public void Read(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num < 0 || num > 0)
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
			return;
		}
		animationColor = reader.OLKEBEHNOBI();
		tweenColor = reader.OLKEBEHNOBI();
		scriptColor = reader.OLKEBEHNOBI();
		customColor = reader.OLKEBEHNOBI();
		fadeAlpha = reader.ReadSingle();
		fadeAlpha = 1f;
		ChangedValue();
	}
}
