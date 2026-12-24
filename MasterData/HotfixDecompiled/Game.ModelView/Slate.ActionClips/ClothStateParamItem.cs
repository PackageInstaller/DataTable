namespace Slate.ActionClips
{
	[Serializable]
	public struct ClothStateParamItem
	{
		[Tooltip("状态机参数名")]
		public string paramName;

		public EClothStateParamType paramType;

		public bool boolValue;

		public int intValue;

		public float floatValue;
	}
}
