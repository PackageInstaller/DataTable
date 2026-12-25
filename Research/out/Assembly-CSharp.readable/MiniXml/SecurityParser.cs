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

	public void LoadXml(string p1)
	{
		root = null;
		stack.Clear();
		Parse(new StringReader(p1), this);
	}

	public SecurityElement ToXml()
	{
		return root;
	}

	public void OnStartParsing(MiniXmlParser p1)
	{
	}

	public void OnProcess(string p1, string p2)
	{
	}

	public void OnIgnorableSpaces(string p1)
	{
	}

	public void OnStart(string p1, IAttributeList p2)
	{
		SecurityElement securityElement = new SecurityElement(p1);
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
		int attrLength = p2.AttrLength;
		for (int i = 0; i < attrLength; i++)
		{
			string name = SecurityElement.Escape(p2.GetAttrName(i));
			string value = SecurityElement.Escape(p2.GetAttrValue(i));
			current.AddAttribute(name, value);
		}
	}

	public void OnEnd(string p1)
	{
		current = (SecurityElement)stack.Pop();
	}

	public void OnChars(string p1)
	{
		current.Text = p1;
	}

	public void OnEndParsing(MiniXmlParser p1)
	{
	}
}
