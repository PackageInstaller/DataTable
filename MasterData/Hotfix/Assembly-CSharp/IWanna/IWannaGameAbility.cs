using System;
using UnityEngine;

namespace IWanna;

[Serializable]
public class IWannaGameAbility
{
	public string Id;

	[SerializeField]
	public IWannaGameAbilityAttributeSet Attributes = new IWannaGameAbilityAttributeSet();

	public bool NLMFJAOFKBL(IWannaGameAbilityAttributeType PAPJDGEPNMB, out float IMBDBDFDNLH)
	{
		return Attributes.EJFKOLNJNDA(PAPJDGEPNMB, out IMBDBDFDNLH);
	}
}
