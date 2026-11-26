using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Core;

public class VarList : IVarList, ITransmitArgs
{
	private List<Var> m_Values = new List<Var>();

	private static IVarList m_Empty = new VarList();

	private static List<VarList> m_UsingList = new List<VarList>(100);

	private static List<VarList> m_FreeList = new List<VarList>(100);

	private static StringBuilder m_SB = new StringBuilder();

	public static IVarList empty => m_Empty;

	public int count => m_Values.Count;

	[Obsolete("请使用 VarList.Get() 获取临时对象")]
	public VarList()
	{
	}

	public static VarList Get()
	{
		if (m_FreeList.Count == 0)
		{
			VarList varList = new VarList();
			m_UsingList.Add(varList);
			return varList;
		}
		int index = m_FreeList.Count - 1;
		VarList varList2 = m_FreeList.get_Item(index);
		m_FreeList.RemoveAt(index);
		m_UsingList.Add(varList2);
		return varList2;
	}

	public static void AutoRelease()
	{
		if (m_UsingList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_UsingList.Count; i++)
		{
			VarList varList = m_UsingList.get_Item(i);
			if (varList.count <= 20)
			{
				if (m_FreeList.Count >= 20)
				{
					break;
				}
				varList.Clear();
				m_FreeList.Add(varList);
			}
		}
		m_UsingList.Clear();
	}

	public IVarList Clone()
	{
		VarList varList = new VarList();
		varList.AddVarList(this);
		return varList;
	}

	public void Clear()
	{
		m_Values.Clear();
	}

	public bool Insert(int index, Var value)
	{
		if (index < 0 || index > m_Values.Count)
		{
			return false;
		}
		m_Values.Insert(index, value);
		return true;
	}

	public bool SetVar(int index, Var value)
	{
		if (index < 0 || index > m_Values.Count)
		{
			return false;
		}
		m_Values.set_Item(index, value);
		return true;
	}

	public void RemoveAt(int index)
	{
		if (index >= 0 && index < m_Values.Count)
		{
			m_Values.RemoveAt(index);
		}
	}

	public VarList AddVar(Var value)
	{
		m_Values.Add(value);
		return this;
	}

	public VarList AddBool(bool value)
	{
		m_Values.Add(new Var(value));
		return this;
	}

	public VarList AddInt(int value)
	{
		m_Values.Add(new Var(value));
		return this;
	}

	public VarList AddUint(uint value)
	{
		m_Values.Add(new Var(value));
		return this;
	}

	public VarList AddLong(long value)
	{
		m_Values.Add(new Var(value));
		return this;
	}

	public VarList AddULong(ulong value)
	{
		m_Values.Add(new Var(value));
		return this;
	}

	public VarList AddFloat(float value)
	{
		m_Values.Add(new Var(value));
		return this;
	}

	public VarList AddDouble(double value)
	{
		m_Values.Add(new Var(value));
		return this;
	}

	public VarList AddV2(Vector2 value)
	{
		m_Values.Add(new Var(value));
		return this;
	}

	public VarList AddV3(Vector3 value)
	{
		m_Values.Add(new Var(value));
		return this;
	}

	public VarList AddQuaternion(Quaternion value)
	{
		m_Values.Add(new Var(value));
		return this;
	}

	public VarList AddString(string value)
	{
		if (value == null)
		{
			MJLog.LogError("[VarList:AddString]string is null.");
		}
		m_Values.Add(new Var(value));
		return this;
	}

	public void AddBinary(byte[] value)
	{
		if (value == null)
		{
			MJLog.LogError("[VarList:AddBinary]binary is null.");
		}
		m_Values.Add(new Var(value));
	}

	public VarList AddObject(object value)
	{
		if (value is Entity)
		{
			MJLog.LogError("VarList内传入了Entity或派生类!", ELogModule.Entity);
		}
		m_Values.Add(new Var(value));
		return this;
	}

	public VarList AddVarList(IVarList varList)
	{
		if (varList == null)
		{
			return this;
		}
		if (this == varList)
		{
			MJLog.LogError("[VarList:AddVarList]VarList want to add self, please check it.");
		}
		int num = varList.count;
		for (int i = 0; i < num; i++)
		{
			m_Values.Add(varList.GetVar(i));
		}
		return this;
	}

	public VarType GetVarType(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return VarType.None;
		}
		return m_Values.get_Item(index).type;
	}

	public Var GetVar(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return Var.zero;
		}
		return m_Values.get_Item(index);
	}

	public bool GetBool(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return false;
		}
		return m_Values.get_Item(index).boolValue;
	}

	public int GetInt(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return 0;
		}
		return m_Values.get_Item(index).intValue;
	}

	public uint GetUint(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return 0u;
		}
		return m_Values.get_Item(index).uintValue;
	}

	public long GetLong(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return 0L;
		}
		return m_Values.get_Item(index).longValue;
	}

	public ulong GetUlong(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return 0uL;
		}
		return m_Values.get_Item(index).ulongValue;
	}

	public float GetFloat(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return 0f;
		}
		return m_Values.get_Item(index).floatValue;
	}

	public double GetDouble(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return 0.0;
		}
		return m_Values.get_Item(index).doubleValue;
	}

	public Vector2 GetV2(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return Vector2.zero;
		}
		return m_Values.get_Item(index).v2Value;
	}

	public Vector3 GetV3(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return Vector3.zero;
		}
		return m_Values.get_Item(index).v3Value;
	}

	public Quaternion GetQuaternion(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return default;
		}
		return m_Values.get_Item(index).quatrenionValue;
	}

	public string GetString(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return string.Empty;
		}
		return m_Values.get_Item(index).stringValue;
	}

	public byte[] GetBinary(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return null;
		}
		return m_Values.get_Item(index).binaryValue;
	}

	public object GetObject(int index)
	{
		if (index < 0 || index >= m_Values.Count)
		{
			return null;
		}
		return m_Values.get_Item(index).userDataValue;
	}

	public static VarList operator <(VarList varList, Var value)
	{
		varList.AddVar(value);
		return varList;
	}

	public static VarList operator <(VarList varList, bool value)
	{
		varList.AddBool(value);
		return varList;
	}

	public static VarList operator <(VarList varList, int value)
	{
		varList.AddInt(value);
		return varList;
	}

	public static VarList operator <(VarList varList, uint value)
	{
		varList.AddUint(value);
		return varList;
	}

	public static VarList operator <(VarList varList, long value)
	{
		varList.AddLong(value);
		return varList;
	}

	public static VarList operator <(VarList varList, float value)
	{
		varList.AddFloat(value);
		return varList;
	}

	public static VarList operator <(VarList varList, ulong value)
	{
		varList.AddULong(value);
		return varList;
	}

	public static VarList operator <(VarList varList, double value)
	{
		varList.AddDouble(value);
		return varList;
	}

	public static VarList operator <(VarList varList, Vector2 value)
	{
		varList.AddV2(value);
		return varList;
	}

	public static VarList operator <(VarList varList, Vector3 value)
	{
		varList.AddV3(value);
		return varList;
	}

	public static VarList operator <(VarList varList, Quaternion value)
	{
		varList.AddQuaternion(value);
		return varList;
	}

	public static VarList operator <(VarList varList, string value)
	{
		varList.AddString(value);
		return varList;
	}

	public static VarList operator <(VarList varList, byte[] value)
	{
		varList.AddBinary(value);
		return varList;
	}

	public static VarList operator <(VarList varList, IVarList value)
	{
		varList.AddVarList(value);
		return varList;
	}

	public static VarList operator <(VarList varList, object value)
	{
		varList.AddObject(value);
		return varList;
	}

	public static VarList operator >(VarList varList, object value)
	{
		varList.AddObject(value);
		return varList;
	}

	public static VarList operator >(VarList varList, Var value)
	{
		varList.AddVar(value);
		return varList;
	}

	public static VarList operator >(VarList varList, bool value)
	{
		varList.AddBool(value);
		return varList;
	}

	public static VarList operator >(VarList varList, int value)
	{
		varList.AddInt(value);
		return varList;
	}

	public static VarList operator >(VarList varList, uint value)
	{
		varList.AddUint(value);
		return varList;
	}

	public static VarList operator >(VarList varList, long value)
	{
		varList.AddLong(value);
		return varList;
	}

	public static VarList operator >(VarList varList, ulong value)
	{
		varList.AddULong(value);
		return varList;
	}

	public static VarList operator >(VarList varList, float value)
	{
		varList.AddFloat(value);
		return varList;
	}

	public static VarList operator >(VarList varList, double value)
	{
		varList.AddDouble(value);
		return varList;
	}

	public static VarList operator >(VarList varList, Vector2 value)
	{
		varList.AddV2(value);
		return varList;
	}

	public static VarList operator >(VarList varList, Vector3 value)
	{
		varList.AddV3(value);
		return varList;
	}

	public static VarList operator >(VarList varList, Quaternion value)
	{
		varList.AddQuaternion(value);
		return varList;
	}

	public static VarList operator >(VarList varList, string value)
	{
		varList.AddString(value);
		return varList;
	}

	public static VarList operator >(VarList varList, byte[] value)
	{
		varList.AddBinary(value);
		return varList;
	}

	public static VarList operator >(VarList varList, IVarList value)
	{
		varList.AddVarList(value);
		return varList;
	}

	public override string ToString()
	{
		m_SB.Length = 0;
		for (int i = 0; i < m_Values.Count; i++)
		{
			m_SB.Append(m_Values.get_Item(i).ToString());
			m_SB.Append(";");
		}
		return m_SB.ToString();
	}
}
