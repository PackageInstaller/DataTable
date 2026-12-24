namespace UnityEngine.AI
{
	[NativeHeader("Modules/AI/Components/OffMeshLink.bindings.h")]
	[MovedFrom("UnityEngine")]
	public struct OffMeshLinkData
	{
		internal int m_Valid;

		internal int m_Activated;

		internal int m_InstanceID;

		internal OffMeshLinkType m_LinkType;

		internal Vector3 m_StartPos;

		internal Vector3 m_EndPos;
	}
}
