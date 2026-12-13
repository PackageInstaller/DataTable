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

	public void LoadXml(string _1)
	{
		root = null;
		stack.Clear();
		Parse(new StringReader(_1), this);
	}

	public SecurityElement ToXml()
	{
		return root;
	}

	public void OnStartParsing(MiniXmlParser _1)
	{
	}

	public void OnProcess(string _1, string _1)
	{
	}

	public void OnIgnorableSpaces(string _1)
	{
	}

	public void OnStart(string _1, IAttributeList _1)
	{
		SecurityElement securityElement = new SecurityElement(_1);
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
		int attrLength = _1.AttrLength;
		for (int i = 0; i < attrLength; i++)
		{
			string name = SecurityElement.Escape(_1.GetAttrName(i));
			string value = SecurityElement.Escape(_1.GetAttrValue(i));
			current.AddAttribute(name, value);
		}
	}

	public void OnEnd(string _1)
	{
		current = (SecurityElement)stack.Pop();
	}

	public void OnChars(string _1)
	{
		current.Text = _1;
	}

	public void OnEndParsing(MiniXmlParser _1)
	{
	}
}
