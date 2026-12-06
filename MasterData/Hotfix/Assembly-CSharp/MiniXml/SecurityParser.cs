using System.Collections;
using System.IO;
using System.Security;

namespace MiniXml;

internal class SecurityParser : MiniXmlParser, MiniXmlParser.IXmlHandler
{
	private SecurityElement root;

	private SecurityElement current;

	private Stack stack;

	public SecurityParser()
	{
		stack = new Stack();
	}

	public void LoadXml(string xml)
	{
		root = null;
		stack.Clear();
		Parse(new StringReader(xml), this);
	}

	public SecurityElement ToXml()
	{
		return root;
	}

	public void OnStartParsing(MiniXmlParser parser)
	{
	}

	public void OnProcess(string name, string text)
	{
	}

	public void OnIgnorableSpaces(string s)
	{
	}

	public void OnStart(string name, IAttributeList attrs)
	{
		SecurityElement securityElement = new SecurityElement(name);
		if (root == null)
		{
			root = securityElement;
			current = securityElement;
		}
		else
		{
			((SecurityElement)stack.Peek()).AddChild(securityElement);
		}
		stack.Push(securityElement);
		current = securityElement;
		int attrLength = attrs.AttrLength;
		for (int i = 0; i < attrLength; i++)
		{
			string name2 = SecurityElement.Escape(attrs.GetAttrName(i));
			string value = SecurityElement.Escape(attrs.GetAttrValue(i));
			current.AddAttribute(name2, value);
		}
	}

	public void OnEnd(string name)
	{
		current = (SecurityElement)stack.Pop();
	}

	public void OnChars(string ch)
	{
		current.Text = ch;
	}

	public void OnEndParsing(MiniXmlParser parser)
	{
	}
}
