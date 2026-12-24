namespace UnityEngine.U2D
{
	[Serializable]
	[NativeHeader("Runtime/2D/Common/SpriteDataAccess.h")]
	[RequiredByNativeCode]
	[NativeHeader("Runtime/2D/Common/SpriteDataMarshalling.h")]
	[NativeType(CodegenOptions.Custom, "ScriptingSpriteBone")]
	[MovedFrom("UnityEngine.Experimental.U2D")]
	public struct SpriteBone
	{
		[SerializeField]
		[NativeName("name")]
		private string m_Name;

		[SerializeField]
		[NativeName("guid")]
		private string m_Guid;

		[NativeName("position")]
		[SerializeField]
		private Vector3 m_Position;

		[NativeName("rotation")]
		[SerializeField]
		private Quaternion m_Rotation;

		[SerializeField]
		[NativeName("length")]
		private float m_Length;

		[SerializeField]
		[NativeName("parentId")]
		private int m_ParentId;

		[SerializeField]
		[NativeName("color")]
		private Color32 m_Color;
	}
}
