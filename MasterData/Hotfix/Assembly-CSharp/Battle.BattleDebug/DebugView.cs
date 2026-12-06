using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using UnityEngine;

namespace Battle.BattleDebug;

public abstract class DebugView : MonoBehaviour
{
	private static readonly Dictionary<Type, Type> MICIAKBHOOH;

	public List<string> SortedMemberName = new List<string>();

	public Dictionary<string, object> MemberValue = new Dictionary<string, object>();

	public static List<Type> EditorCustomInspector;

	[CompilerGenerated]
	private object HJECIPAHCOM__BackingField;

	[CompilerGenerated]
	private Type OLBDAFDHFBE__BackingField;

	public object KKGEHCPMFDC
	{
		[CompilerGenerated]
		get
		{
			return HJECIPAHCOM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HJECIPAHCOM__BackingField = value;
		}
	}

	public Type DEJHKFNMLIE
	{
		[CompilerGenerated]
		get
		{
			return OLBDAFDHFBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLBDAFDHFBE__BackingField = value;
		}
	}

	private static Type PEOMKNIONKI(Type FKCMHDJBFPF)
	{
		Type key = FKCMHDJBFPF;
		if (MICIAKBHOOH.ContainsKey(key))
		{
			return MICIAKBHOOH.get_Item(key);
		}
		if (FKCMHDJBFPF.IsArray)
		{
			return typeof(ICollectionDebugView);
		}
		if (FKCMHDJBFPF.IsGenericType && !FKCMHDJBFPF.IsGenericTypeDefinition)
		{
			key = FKCMHDJBFPF.GetGenericTypeDefinition();
			return PEOMKNIONKI(key);
		}
		return typeof(ObjectDebugView);
	}

	protected bool GPMNJHOFCOF(Type PAPJDGEPNMB)
	{
		if (!PAPJDGEPNMB.IsPrimitive && !PAPJDGEPNMB.IsEnum)
		{
			return EditorCustomInspector.Contains(PAPJDGEPNMB);
		}
		return true;
	}

	public static DebugView DBHKJCPNMLM(Transform NMMILDIJDLE, string NDAHIIHABME, object IMBDBDFDNLH, Type PAPJDGEPNMB)
	{
		Type type = PEOMKNIONKI(PAPJDGEPNMB);
		GameObject gameObject = new GameObject(NDAHIIHABME, type);
		gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		DebugView component = gameObject.GetComponent<DebugView>();
		component.LPGHBBNLIFA(PAPJDGEPNMB, IMBDBDFDNLH);
		return component;
	}

	static DebugView()
	{
		MICIAKBHOOH = new Dictionary<Type, Type>();
		EditorCustomInspector = new List<Type>();
		MICIAKBHOOH.Add(typeof(Dictionary<, >), typeof(ICollectionDebugView));
		MICIAKBHOOH.Add(typeof(List<>), typeof(ICollectionDebugView));
		MICIAKBHOOH.Add(typeof(Queue), typeof(ICollectionDebugView));
		MICIAKBHOOH.Add(typeof(Queue<>), typeof(ICollectionDebugView));
		MICIAKBHOOH.Add(typeof(RepeatedField<>), typeof(ICollectionDebugView));
		MICIAKBHOOH.Add(typeof(MapField<, >), typeof(ICollectionDebugView));
		MICIAKBHOOH.Add(typeof(KeyValuePair<, >), typeof(KeyValuePairDebugView));
	}

	public void LPGHBBNLIFA(Type CBKPFODNJLH, object BPNAMLNEDMJ)
	{
		DEJHKFNMLIE = CBKPFODNJLH;
		KKGEHCPMFDC = BPNAMLNEDMJ;
	}

	public abstract void FFEPMHOEBGL();
}
