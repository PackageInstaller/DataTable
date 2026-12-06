using System;
using System.IO;

namespace Utage;

public class AdvMessageWindow
{
	public string Name { get; protected set; }

	public TextData Text { get; protected set; }

	public string NameText { get; protected set; }

	public float TextFadeTime { get; protected set; }

	public string CharacterLabel { get; protected set; }

	public int TextLength { get; protected set; }

	public int TextMax { get; protected set; }

	public IAdvMessageWindow MessageWindow { get; set; }

	public AdvMessageWindow(IAdvMessageWindow messageWindow)
	{
		MessageWindow = messageWindow;
		Name = MessageWindow.gameObject.name;
		Clear();
	}

	private void Clear()
	{
		Text = new TextData("");
		NameText = string.Empty;
		CharacterLabel = string.Empty;
		TextLength = -1;
	}

	public virtual void ChangeActive(bool isActive, bool needHideDefaultTop = false)
	{
		if (!isActive)
		{
			Clear();
		}
		MessageWindow.OnChangeActive(isActive, needHideDefaultTop);
	}

	internal void Reset()
	{
		Clear();
		MessageWindow.OnReset();
	}

	internal void Destroy()
	{
		Text = TextData.Empty;
		NameText = string.Empty;
		CharacterLabel = string.Empty;
		TextLength = -1;
		MessageWindow.OnReset();
	}

	internal void ChangeCurrent(bool isCurrent)
	{
		MessageWindow.OnChangeCurrent(isCurrent);
	}

	internal void FadeOut(Action callback)
	{
		MessageWindow.FadeOut(callback);
	}

	internal void PageTextChange(AdvPage page, float textFadeTime)
	{
		Text = page.TextData;
		NameText = page.NameText;
		CharacterLabel = page.CharacterLabel;
		TextLength = page.CurrentTextLengthMax;
		TextFadeTime = textFadeTime;
		MessageWindow.OnTextChanged(this, textFadeTime);
	}

	internal void ReadPageData(BinaryReader reader)
	{
		Text = new TextData(reader.ReadString());
		NameText = reader.ReadString();
		CharacterLabel = reader.ReadString();
		TextLength = -1;
		MessageWindow.OnTextChanged(this);
	}

	internal void WritePageData(BinaryWriter writer)
	{
		writer.Write(Text.OriginalText);
		writer.Write(NameText);
		writer.Write(CharacterLabel);
	}
}
