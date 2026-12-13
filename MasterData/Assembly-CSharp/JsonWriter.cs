using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

public class JsonWriter
{
	private static NumberFormatInfo number_format;

	private WriterContext context;

	private Stack<WriterContext> ctx_stack;

	private bool has_reached_end;

	private char[] hex_seq;

	private int indentation;

	private int indent_value;

	private StringBuilder inst_string_builder;

	private bool pretty_print;

	private bool validate;

	private TextWriter writer;

	public int IndentValue
	{
		get
		{
			return indent_value;
		}
		set
		{
			indentation = indentation / indent_value * value;
			indent_value = value;
		}
	}

	public bool PrettyPrint
	{
		get
		{
			return pretty_print;
		}
		set
		{
			pretty_print = value;
		}
	}

	public TextWriter TextWriter => writer;

	public bool Validate
	{
		get
		{
			return validate;
		}
		set
		{
			validate = value;
		}
	}

	static JsonWriter()
	{
		number_format = NumberFormatInfo.InvariantInfo;
	}

	public JsonWriter()
	{
		inst_string_builder = new StringBuilder();
		writer = new StringWriter(inst_string_builder);
		Init();
	}

	public JsonWriter(StringBuilder _1)
		: this(new StringWriter(_1))
	{
	}

	public JsonWriter(TextWriter _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer = _1;
		Init();
	}

	private void DoValidation(Condition _1)
	{
		if (!context.ExpectingValue)
		{
			context.Count++;
		}
		if (!validate)
		{
			return;
		}
		if (has_reached_end)
		{
			throw new JsonException("A complete JSON symbol has already been written");
		}
		switch (_1)
		{
		case Condition.InArray:
			if (!context.InArray)
			{
				throw new JsonException("Can't close an array here");
			}
			break;
		case Condition.InObject:
			if (!context.InObject || context.ExpectingValue)
			{
				throw new JsonException("Can't close an object here");
			}
			break;
		case Condition.NotAProperty:
			if (context.InObject && !context.ExpectingValue)
			{
				throw new JsonException("Expected a property");
			}
			break;
		case Condition.Property:
			if (!context.InObject || context.ExpectingValue)
			{
				throw new JsonException("Can't add a property here");
			}
			break;
		case Condition.Value:
			if (!context.InArray && (!context.InObject || !context.ExpectingValue))
			{
				throw new JsonException("Can't add a value here");
			}
			break;
		}
	}

	private void Init()
	{
		has_reached_end = false;
		hex_seq = new char[4];
		indentation = 0;
		indent_value = 4;
		pretty_print = false;
		validate = true;
		ctx_stack = new Stack<WriterContext>();
		context = new WriterContext();
		ctx_stack.Push(context);
	}

	private static void IntToHex(int _1, char[] _1)
	{
		for (int i = 0; i < 4; i++)
		{
			int num = _1 % 16;
			if (num < 10)
			{
				_1[3 - i] = (char)(48 + num);
			}
			else
			{
				_1[3 - i] = (char)(65 + (num - 10));
			}
			_1 >>= 4;
		}
	}

	private void Indent()
	{
		if (pretty_print)
		{
			indentation += indent_value;
		}
	}

	private void Put(string _1)
	{
		if (pretty_print && !context.ExpectingValue)
		{
			for (int i = 0; i < indentation; i++)
			{
				writer.Write(' ');
			}
		}
		writer.Write(_1);
	}

	private void PutNewline()
	{
		PutNewline(_1: true);
	}

	private void PutNewline(bool _1)
	{
		if (_1 && !context.ExpectingValue && context.Count > 1)
		{
			writer.Write(',');
		}
		if (pretty_print && !context.ExpectingValue)
		{
			writer.Write('\n');
		}
	}

	private void PutString(string _1)
	{
		Put(string.Empty);
		writer.Write('"');
		int length = _1.Length;
		for (int i = 0; i < length; i++)
		{
			switch (_1.get_Chars(i))
			{
			case '\n':
				writer.Write("\\n");
				continue;
			case '\r':
				writer.Write("\\r");
				continue;
			case '\t':
				writer.Write("\\t");
				continue;
			case '"':
			case '\\':
				writer.Write('\\');
				writer.Write(_1.get_Chars(i));
				continue;
			case '\f':
				writer.Write("\\f");
				continue;
			case '\b':
				writer.Write("\\b");
				continue;
			}
			if (_1.get_Chars(i) >= ' ' && _1.get_Chars(i) <= '~')
			{
				writer.Write(_1.get_Chars(i));
				continue;
			}
			IntToHex(_1.get_Chars(i), hex_seq);
			writer.Write("\\u");
			writer.Write(hex_seq);
		}
		writer.Write('"');
	}

	private void Unindent()
	{
		if (pretty_print)
		{
			indentation -= indent_value;
		}
	}

	public override string ToString()
	{
		if (inst_string_builder == null)
		{
			return string.Empty;
		}
		return inst_string_builder.ToString();
	}

	public void Reset()
	{
		has_reached_end = false;
		ctx_stack.Clear();
		context = new WriterContext();
		ctx_stack.Push(context);
		if (inst_string_builder != null)
		{
			inst_string_builder.Remove(0, inst_string_builder.Length);
		}
	}

	public void Write(bool _1)
	{
		DoValidation(Condition.Value);
		PutNewline();
		Put(_1 ? "true" : "false");
		context.ExpectingValue = false;
	}

	public void Write(decimal _1)
	{
		DoValidation(Condition.Value);
		PutNewline();
		Put(Convert.ToString(_1, number_format));
		context.ExpectingValue = false;
	}

	public void Write(double _1)
	{
		DoValidation(Condition.Value);
		PutNewline();
		string text = Convert.ToString(_1, number_format);
		Put(text);
		if (text.IndexOf('.') == -1 && text.IndexOf('E') == -1)
		{
			writer.Write(".0");
		}
		context.ExpectingValue = false;
	}

	public void Write(int _1)
	{
		DoValidation(Condition.Value);
		PutNewline();
		Put(Convert.ToString(_1, number_format));
		context.ExpectingValue = false;
	}

	public void Write(long _1)
	{
		DoValidation(Condition.Value);
		PutNewline();
		Put(Convert.ToString(_1, number_format));
		context.ExpectingValue = false;
	}

	public void Write(string _1)
	{
		DoValidation(Condition.Value);
		PutNewline();
		if (_1 == null)
		{
			Put("null");
		}
		else
		{
			PutString(_1);
		}
		context.ExpectingValue = false;
	}

	public void Write(ulong _1)
	{
		DoValidation(Condition.Value);
		PutNewline();
		Put(Convert.ToString(_1, number_format));
		context.ExpectingValue = false;
	}

	public void WriteArrayEnd()
	{
		DoValidation(Condition.InArray);
		PutNewline(_1: false);
		ctx_stack.Pop();
		if (ctx_stack.Count == 1)
		{
			has_reached_end = true;
		}
		else
		{
			context = ctx_stack.Peek();
			context.ExpectingValue = false;
		}
		Unindent();
		Put("]");
	}

	public void WriteArrayStart()
	{
		DoValidation(Condition.NotAProperty);
		PutNewline();
		Put("[");
		context = new WriterContext();
		context.InArray = true;
		ctx_stack.Push(context);
		Indent();
	}

	public void WriteObjectEnd()
	{
		DoValidation(Condition.InObject);
		PutNewline(_1: false);
		ctx_stack.Pop();
		if (ctx_stack.Count == 1)
		{
			has_reached_end = true;
		}
		else
		{
			context = ctx_stack.Peek();
			context.ExpectingValue = false;
		}
		Unindent();
		Put("}");
	}

	public void WriteObjectStart()
	{
		DoValidation(Condition.NotAProperty);
		PutNewline();
		Put("{");
		context = new WriterContext();
		context.InObject = true;
		ctx_stack.Push(context);
		Indent();
	}

	public void WritePropertyName(string _1)
	{
		DoValidation(Condition.Property);
		PutNewline();
		PutString(_1);
		if (pretty_print)
		{
			if (_1.Length > context.Padding)
			{
				context.Padding = _1.Length;
			}
			for (int num = context.Padding - _1.Length; num >= 0; num--)
			{
				writer.Write(' ');
			}
			writer.Write(": ");
		}
		else
		{
			writer.Write(':');
		}
		context.ExpectingValue = true;
	}
}
