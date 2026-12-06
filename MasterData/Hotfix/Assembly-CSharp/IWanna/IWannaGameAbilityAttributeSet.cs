using System;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace IWanna;

[Serializable]
public class IWannaGameAbilityAttributeSet
{
	private SerializedDictionary<IWannaGameAbilityAttributeType, float> attributes = new SerializedDictionary<IWannaGameAbilityAttributeType, float>();

	public void NIJCKENBIHJ()
	{
		attributes.Clear();
	}

	public void FEFCMDCNIAL(IWannaGameAbilityAttributeType PAPJDGEPNMB, float IMBDBDFDNLH)
	{
		((Dictionary<IWannaGameAbilityAttributeType, float>)attributes).set_Item(PAPJDGEPNMB, IMBDBDFDNLH);
	}

	public float GMBACJEEACH(IWannaGameAbilityAttributeType PAPJDGEPNMB, float IEMBGKKIHJK = 0f)
	{
		if (!attributes.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return IEMBGKKIHJK;
		}
		return value;
	}

	public bool EJFKOLNJNDA(IWannaGameAbilityAttributeType PAPJDGEPNMB, out float IMBDBDFDNLH)
	{
		return attributes.TryGetValue(PAPJDGEPNMB, out IMBDBDFDNLH);
	}
}
