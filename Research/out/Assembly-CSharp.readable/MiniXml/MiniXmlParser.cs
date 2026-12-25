using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;

namespace MiniXml;

internal class MiniXmlParser
{
	public interface IXmlHandler
	{
		void OnStartParsing(MiniXmlParser p1);

		void OnEndParsing(MiniXmlParser p1);

		void OnStart(string p1, IAttributeList p2);

		void OnEnd(string p1);

		void OnProcess(string p1, string p2);

		void OnChars(string p1);

		void OnIgnorableSpaces(string p1);
	}

	public interface IAttributeList
	{
		int AttrLength { get; }

		bool IsEmpty { get; }

		string[] Names { get; }

		string[] Values { get; }

		string GetAttrName(int p1);

		string GetAttrValue(int p1);

		string GetAttrValue(string p1);
	}

	private class AttributeListImpl : IAttributeList
	{
		private ArrayList attrNames = new ArrayList();

		private ArrayList attrValues = new ArrayList();

		public int AttrLength => attrNames.Count;

		public bool IsEmpty => attrNames.Count == 0;

		public string[] Names => (string[])attrNames.ToArray(typeof(string));

		public string[] Values => (string[])attrValues.ToArray(typeof(string));

		public string GetAttrName(int p1)
		{
			return (string)attrNames.get_Item(p1);
		}

		public string GetAttrValue(int p1)
		{
			return (string)attrValues.get_Item(p1);
		}

		public string GetAttrValue(string p1)
		{
			for (int i = 0; i < attrNames.Count; i++)
			{
				if ((string)attrNames.get_Item(i) == p1)
				{
					return (string)attrValues.get_Item(i);
				}
			}
			return null;
		}

		internal void Clear()
		{
			attrNames.Clear();
			attrValues.Clear();
		}

		internal void Add(string p1, string p2)
		{
			attrNames.Add(p1);
			attrValues.Add(p2);
		}
	}

	private IXmlHandler xmlHandler_;

	private TextReader textReader_;

	private Stack elementNames_ = new Stack();

	private Stack xmlSpaces_ = new Stack();

	private string xmlBlank_;

	private StringBuilder stringBuffer_ = new StringBuilder(200);

	private char[] nameBufferArray_ = new char[30];

	private bool isBlank_;

	private AttributeListImpl _attributes = new AttributeListImpl();

	private int line = 1;

	private int column;

	private bool resetCol_;

	private static bool IsUnicodeSep(char p1, bool p2)
	{
		switch (char.GetUnicodeCategory(p1))
		{
		case UnicodeCategory.UppercaseLetter:
		case UnicodeCategory.LowercaseLetter:
		case UnicodeCategory.TitlecaseLetter:
		case UnicodeCategory.OtherLetter:
		case UnicodeCategory.LetterNumber:
			return true;
		case UnicodeCategory.ModifierLetter:
		case UnicodeCategory.NonSpacingMark:
		case UnicodeCategory.SpacingCombiningMark:
		case UnicodeCategory.EnclosingMark:
		case UnicodeCategory.DecimalDigitNumber:
			return !p2;
		default:
			return false;
		}
	}

	private Exception ErrorMsg_(string p1)
	{
		return new MiniXmlParserException(p1, line, column);
	}

	private Exception UnexpectedEndException_()
	{
		string[] array = new string[elementNames_.Count];
		((ICollection)elementNames_).CopyTo((Array)array, 0);
		return ErrorMsg_(string.Format("Unexpected end of stream. Element stack content is {0}", string.Join(",", array)));
	}

	private bool IsNameChararcter_(char p1, bool p2)
	{
		switch (p1)
		{
		case ':':
		case '_':
			return true;
		case '-':
		case '.':
			return !p2;
		default:
			if (p1 > 'Ā')
			{
				if (p1 == 'ՙ' || p1 == 'ۥ' || p1 == 'ۦ')
				{
					return true;
				}
				if ('ʻ' <= p1 && p1 <= 'ˁ')
				{
					return true;
				}
			}
			return IsUnicodeSep(p1, p2);
		}
	}

	private bool IsBlank_(int p1)
	{
		if ((uint)(p1 - 9) <= 1u || p1 == 13 || p1 == 32)
		{
			return true;
		}
		return false;
	}

	public void SkipBlank()
	{
		SkipBlanks_(p1: false);
	}

	public void SkipBlanks_(bool p1)
	{
		while (true)
		{
			int num = PeekNext_();
			if ((uint)(num - 9) > 1u && num != 13 && num != 32)
			{
				break;
			}
			ReadNext_();
			if (p1)
			{
				p1 = false;
			}
		}
		if (p1)
		{
			throw ErrorMsg_("Whitespace is expected.");
		}
	}

	private void HandleBlank_()
	{
		while (IsBlank_(PeekNext_()))
		{
			stringBuffer_.Append((char)ReadNext_());
		}
		if (PeekNext_() != 60 && PeekNext_() >= 0)
		{
			isBlank_ = false;
		}
	}

	private int ReadNext_()
	{
		int num = textReader_.Read();
		if (num == 10)
		{
			resetCol_ = true;
		}
		if (resetCol_)
		{
			line++;
			resetCol_ = false;
			column = 1;
			return num;
		}
		column++;
		return num;
	}

	private int PeekNext_()
	{
		return textReader_.Peek();
	}

	public void Expect(int p1)
	{
		int num = ReadNext_();
		if (num < 0)
		{
			throw UnexpectedEndException_();
		}
		if (num != p1)
		{
			throw ErrorMsg_($"Expected '{(char)p1}' but got {(char)num}");
		}
	}

	public string ReadName()
	{
		int num = 0;
		if (PeekNext_() < 0 || !IsNameChararcter_((char)PeekNext_(), p2: true))
		{
			throw ErrorMsg_("XML name start character is expected.");
		}
		for (int num2 = PeekNext_(); num2 >= 0; num2 = PeekNext_())
		{
			char c = (char)num2;
			if (!IsNameChararcter_(c, p2: false))
			{
				break;
			}
			if (num == nameBufferArray_.Length)
			{
				char[] destinationArray = new char[num * 2];
				Array.Copy(nameBufferArray_, 0, destinationArray, 0, num);
				nameBufferArray_ = destinationArray;
			}
			nameBufferArray_[num++] = c;
			ReadNext_();
		}
		if (num == 0)
		{
			throw ErrorMsg_("Valid XML name is expected.");
		}
		return new string(nameBufferArray_, 0, num);
	}

	public void Parse(TextReader p1, IXmlHandler p2)
	{
		textReader_ = p1;
		xmlHandler_ = p2;
		p2.OnStartParsing(this);
		while (PeekNext_() >= 0)
		{
			ReadAll();
		}
		HandleBufferContent_();
		if (elementNames_.Count > 0)
		{
			throw ErrorMsg_($"Insufficient close tag: {elementNames_.Peek()}");
		}
		p2.OnEndParsing(this);
		Cleanup();
	}

	private string ReadUntil_(char p1, bool p2)
	{
		while (true)
		{
			if (PeekNext_() < 0)
			{
				throw UnexpectedEndException_();
			}
			char c = (char)ReadNext_();
			if (c == p1)
			{
				break;
			}
			if (p2 && c == '&')
			{
				ReadRef_();
			}
			else
			{
				stringBuffer_.Append(c);
			}
		}
		string result = stringBuffer_.ToString();
		stringBuffer_.Length = 0;
		return result;
	}

	private void Cleanup()
	{
		line = 1;
		column = 0;
		xmlHandler_ = null;
		textReader_ = null;
		elementNames_.Clear();
		xmlSpaces_.Clear();
		_attributes.Clear();
		stringBuffer_.Length = 0;
		xmlBlank_ = null;
		isBlank_ = false;
	}

	public void ReadAll()
	{
		if (IsBlank_(PeekNext_()))
		{
			if (stringBuffer_.Length == 0)
			{
				isBlank_ = true;
			}
			HandleBlank_();
		}
		if (PeekNext_() == 60)
		{
			ReadNext_();
			switch (PeekNext_())
			{
			case 33:
				ReadNext_();
				if (PeekNext_() == 91)
				{
					ReadNext_();
					if (ReadName() != "CDATA")
					{
						throw ErrorMsg_("Invalid declaration markup");
					}
					Expect(91);
					ReadCDATA_();
					break;
				}
				if (PeekNext_() == 45)
				{
					ReadComment_();
					break;
				}
				if (ReadName() != "DOCTYPE")
				{
					throw ErrorMsg_("Invalid declaration markup.");
				}
				throw ErrorMsg_("This parser does not support document type.");
			case 63:
			{
				HandleBufferContent_();
				ReadNext_();
				string text = ReadName();
				SkipBlank();
				string text3 = string.Empty;
				if (PeekNext_() != 63)
				{
					while (true)
					{
						text3 += ReadUntil_('?', p2: false);
						if (PeekNext_() == 62)
						{
							break;
						}
						text3 += "?";
					}
				}
				xmlHandler_.OnProcess(text, text3);
				Expect(62);
				break;
			}
			case 47:
			{
				HandleBufferContent_();
				if (elementNames_.Count == 0)
				{
					throw UnexpectedEndException_();
				}
				ReadNext_();
				string text = ReadName();
				SkipBlank();
				string text2 = (string)elementNames_.Pop();
				xmlSpaces_.Pop();
				if (xmlSpaces_.Count > 0)
				{
					xmlBlank_ = (string)xmlSpaces_.Peek();
				}
				else
				{
					xmlBlank_ = null;
				}
				if (text != text2)
				{
					throw ErrorMsg_($"End tag mismatch: expected {text2} but found {text}");
				}
				xmlHandler_.OnEnd(text);
				Expect(62);
				break;
			}
			default:
			{
				HandleBufferContent_();
				string text = ReadName();
				while (PeekNext_() != 62 && PeekNext_() != 47)
				{
					ReadAttr_(_attributes);
				}
				xmlHandler_.OnStart(text, _attributes);
				_attributes.Clear();
				SkipBlank();
				if (PeekNext_() == 47)
				{
					ReadNext_();
					xmlHandler_.OnEnd(text);
				}
				else
				{
					elementNames_.Push(text);
					xmlSpaces_.Push(xmlBlank_);
				}
				Expect(62);
				break;
			}
			}
		}
		else
		{
			ReadChars_();
		}
	}

	private void ReadChars_()
	{
		isBlank_ = false;
		while (true)
		{
			switch (PeekNext_())
			{
			case -1:
			case 60:
				return;
			case 38:
				ReadNext_();
				ReadRef_();
				break;
			default:
				stringBuffer_.Append((char)ReadNext_());
				break;
			}
		}
	}

	private void ReadRef_()
	{
		if (PeekNext_() == 35)
		{
			ReadNext_();
			ReadCharRef_();
			return;
		}
		string text = ReadName();
		Expect(59);
		switch (text)
		{
		case "amp":
			stringBuffer_.Append('&');
			break;
		case "quot":
			stringBuffer_.Append('"');
			break;
		case "apos":
			stringBuffer_.Append('\'');
			break;
		case "lt":
			stringBuffer_.Append('<');
			break;
		case "gt":
			stringBuffer_.Append('>');
			break;
		default:
			throw ErrorMsg_("General non-predefined entity reference is not supported in this parser.");
		}
	}

	private void HandleBufferContent_()
	{
		if (stringBuffer_.Length != 0)
		{
			if (isBlank_)
			{
				xmlHandler_.OnIgnorableSpaces(stringBuffer_.ToString());
			}
			else
			{
				xmlHandler_.OnChars(stringBuffer_.ToString());
			}
			stringBuffer_.Length = 0;
			isBlank_ = false;
		}
	}

	private int ReadCharRef_()
	{
		int num = 0;
		if (PeekNext_() == 120)
		{
			ReadNext_();
			for (int num2 = PeekNext_(); num2 >= 0; num2 = PeekNext_())
			{
				if (48 <= num2 && num2 <= 57)
				{
					num <<= 4 + num2 - 48;
				}
				else if (65 <= num2 && num2 <= 70)
				{
					num <<= 4 + num2 - 65 + 10;
				}
				else
				{
					if (97 > num2 || num2 > 102)
					{
						break;
					}
					num <<= 4 + num2 - 97 + 10;
				}
				ReadNext_();
			}
		}
		else
		{
			int num3 = PeekNext_();
			while (num3 >= 0 && 48 <= num3 && num3 <= 57)
			{
				num <<= 4 + num3 - 48;
				ReadNext_();
				num3 = PeekNext_();
			}
		}
		return num;
	}

	private void ReadAttr_(AttributeListImpl p1)
	{
		SkipBlanks_(p1: true);
		if (PeekNext_() != 47 && PeekNext_() != 62)
		{
			string text = ReadName();
			SkipBlank();
			Expect(61);
			SkipBlank();
			string p2 = ReadNext_() switch
			{
				39 => ReadUntil_('\'', p2: true), 
				34 => ReadUntil_('"', p2: true), 
				_ => throw ErrorMsg_("Invalid attribute value markup."), 
			};
			if (text == "xml:space")
			{
				xmlBlank_ = p2;
			}
			p1.Add(text, p2);
		}
	}

	private void ReadComment_()
	{
		Expect(45);
		Expect(45);
		while (ReadNext_() != 45 || ReadNext_() != 45)
		{
		}
		if (ReadNext_() != 62)
		{
			throw ErrorMsg_("'--' is not allowed inside comment markup.");
		}
	}

	private void ReadCDATA_()
	{
		int num = 0;
		while (PeekNext_() >= 0)
		{
			char c = (char)ReadNext_();
			switch (c)
			{
			case ']':
				num++;
				continue;
			case '>':
				if (num > 1)
				{
					for (int num2 = num; num2 > 2; num2--)
					{
						stringBuffer_.Append(']');
					}
					return;
				}
				break;
			}
			for (int i = 0; i < num; i++)
			{
				stringBuffer_.Append(']');
			}
			num = 0;
			stringBuffer_.Append(c);
		}
		throw UnexpectedEndException_();
	}
}
