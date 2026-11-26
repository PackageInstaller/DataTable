using System;
using Lens.Framework;

namespace Azur.Gameplay.WorldAbility.Ecology;

public class EcologyDataBase : IEcologyData, IClass
{
	private int m_EcologyId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetEcologyId(int id)
	{
		m_EcologyId = id;
	}

	public EcologyActionType GetEcologyActionType()
	{
		return OnGetEcologyActionType();
	}

	protected virtual EcologyActionType OnGetEcologyActionType()
	{
		throw new NotImplementedException();
	}

	public int GetEcologyId()
	{
		return m_EcologyId;
	}

	public void OnReset()
	{
		OnRelease();
	}

	protected virtual void OnRelease()
	{
	}
}
