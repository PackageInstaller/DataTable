using System;
using System.Collections.Generic;
using Framework.Runtime;
using LogEngine;

public static class EBCIGDFPNIH
{
	private static readonly global::LJKDKJLMENA<FrameworkComponent> NKODJCNMJOH = new global::LJKDKJLMENA<FrameworkComponent>();

	internal const int GNMIOHOCBEC = 0;

	public static FrameworkComponent HFDJAMHIMAA(string GIDBNECCLLE)
	{
		for (LinkedListNode<FrameworkComponent> linkedListNode = NKODJCNMJOH.AMIMBJODCHH; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			Type type = linkedListNode.Value.GetType();
			if (type.FullName == GIDBNECCLLE || type.Name == GIDBNECCLLE)
			{
				return linkedListNode.Value;
			}
		}
		return null;
	}

	public static FrameworkComponent HFDJAMHIMAA(Type PAPJDGEPNMB)
	{
		for (LinkedListNode<FrameworkComponent> linkedListNode = NKODJCNMJOH.AMIMBJODCHH; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			if (linkedListNode.Value.GetType() == PAPJDGEPNMB)
			{
				return linkedListNode.Value;
			}
		}
		return null;
	}

	internal static void NADGIAODAEB(FrameworkComponent OHLMGLFFDEH)
	{
		if (OHLMGLFFDEH == null)
		{
			LoggerHelper.Error("Game Framework component is invalid.");
			return;
		}
		Type type = OHLMGLFFDEH.GetType();
		for (LinkedListNode<FrameworkComponent> linkedListNode = NKODJCNMJOH.AMIMBJODCHH; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			if (linkedListNode.Value.GetType() == type)
			{
				LoggerHelper.Error("Game Framework component type '" + type.FullName + "' is already exist.");
				return;
			}
		}
		NKODJCNMJOH.FKPMEJDGPIH(OHLMGLFFDEH);
	}

	public static T HFDJAMHIMAA<T>() where T : FrameworkComponent
	{
		return (T)HFDJAMHIMAA(typeof(T));
	}
}
