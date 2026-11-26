using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class InputFieldData : CaptureData<InputField>, IEquatable<InputFieldData>
{
	public string text;

	public int characterLimit;

	public InputField.ContentType contentType;

	public InputField.LineType lineType;

	public InputField.InputType inputType;

	public TouchScreenKeyboardType keyboardType;

	public override void Capture(InputField c)
	{
		text = c.text;
		characterLimit = c.characterLimit;
		contentType = c.contentType;
		lineType = c.lineType;
		inputType = c.inputType;
		keyboardType = c.keyboardType;
	}

	public override void ApplyTo(InputField c)
	{
		c.text = text;
		c.characterLimit = characterLimit;
		c.contentType = contentType;
		c.lineType = lineType;
		c.inputType = inputType;
		c.keyboardType = keyboardType;
	}

	public bool Equals(InputFieldData o)
	{
		if (o == null)
		{
			return false;
		}
		if (text == o.text && characterLimit == o.characterLimit && contentType == o.contentType && lineType == o.lineType && inputType == o.inputType)
		{
			return keyboardType == o.keyboardType;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as InputFieldData);
	}
}
