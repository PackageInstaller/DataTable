using System;

namespace BlackJack.BJFramework.Runtime.Prefab;

[Serializable]
public struct ControllerDesc
{
	public string m_ctrlName;

	public TypeDNName m_ctrlTypeDNName;

	public string m_luaModuleName;

	public string m_attachPath;
}
