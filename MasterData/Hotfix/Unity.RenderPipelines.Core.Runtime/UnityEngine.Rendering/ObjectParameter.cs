using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace UnityEngine.Rendering;

[Serializable]
[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class ObjectParameter<T> : VolumeParameter<T>
{
	internal ReadOnlyCollection<VolumeParameter> parameters { get; private set; }

	public sealed override bool overrideState
	{
		get
		{
			/*Error: Unknown opcode: 0x24*/;
		}
		set
		{
			m_OverrideState = true;
		}
	}

	public sealed override T value
	{
		get
		{
			return m_Value;
		}
		set
		{
			m_Value = value;
			if (m_Value == null)
			{
				parameters = null;
				return;
			}
			parameters = (from t in m_Value.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public).Where((FieldInfo t) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE3*/;
				})
					.OrderBy((Func<FieldInfo, int>)((FieldInfo t) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xE5*/;
					}))
				select (VolumeParameter)t.GetValue(m_Value)).ToList().AsReadOnly();
		}
	}

	public ObjectParameter(T value)
	{
		m_OverrideState = true;
		this.value = value;
	}

	internal override void Interp(VolumeParameter from, VolumeParameter to, float t)
	{
		if (m_Value == null)
		{
			return;
		}
		ReadOnlyCollection<VolumeParameter> readOnlyCollection = parameters;
		ReadOnlyCollection<VolumeParameter> readOnlyCollection2 = ((ObjectParameter<T>)from).parameters;
		ReadOnlyCollection<VolumeParameter> readOnlyCollection3 = ((ObjectParameter<T>)to).parameters;
		for (int i = 0; i < readOnlyCollection2.Count; i++)
		{
			readOnlyCollection.get_Item(i).overrideState = readOnlyCollection3.get_Item(i).overrideState;
			if (readOnlyCollection3.get_Item(i).overrideState)
			{
				readOnlyCollection.get_Item(i).Interp(readOnlyCollection2.get_Item(i), readOnlyCollection3.get_Item(i), t);
			}
		}
	}
}
