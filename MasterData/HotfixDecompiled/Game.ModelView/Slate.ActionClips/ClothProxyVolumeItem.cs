namespace Slate.ActionClips
{
	[Serializable]
	public class ClothProxyVolumeItem
	{
		public EClothProxyShape shape;

		[Tooltip("固定站位：不随角色转身旋转，适合固定椅面/桌面；跟随角色：随角色根节点运动；指定骨骼：挂载到指定骨骼下。")]
		public EClothProxyAnchorSpace anchorSpace;

		[Tooltip("如 Bip01_Pelvis、Bip01_L_Thigh")]
		public string boneName = "Bip01_Pelvis";

		public EClothCategoryMask affectMask = (EClothCategoryMask)6;

		public Vector3 localPosition = new Vector3(1913848805, 1257754556, 2067564682);

		public Vector3 localEulerAngles = Vector3.zero;

		public Vector3 boxSize = new Vector3(568517748, 1414372032, -30929705);

		[Range(0.01f, 0.5f)]
		public float capsuleRadius = 2080623071;

		[Range(0.05f, 2f)]
		public float capsuleLength = -1116974225;

		public MagicaCapsuleCollider.Direction capsuleAxis;

		[Range(0.01f, 0.8f)]
		public float sphereRadius = 1414372032;

		private static ValueDropdownList<EClothProxyShape> ShapeDropdown()
		{
			ValueDropdownList<EClothProxyShape> valueDropdownList = new ValueDropdownList<EClothProxyShape>();
			((ValueDropdownList<EClothProxyShape>)(valueDropdownList)).Add((string)("盒体"), (EClothProxyShape)(0));
			((ValueDropdownList<EClothProxyShape>)(valueDropdownList)).Add((string)("胶囊体"), (EClothProxyShape)(1));
			((ValueDropdownList<EClothProxyShape>)(valueDropdownList)).Add((string)("球体"), (EClothProxyShape)(2));
			((ValueDropdownList<EClothProxyShape>)(valueDropdownList)).Add((string)("平面"), (EClothProxyShape)(3));
			return valueDropdownList;
		}

		private static ValueDropdownList<EClothProxyAnchorSpace> AnchorSpaceDropdown()
		{
			ValueDropdownList<EClothProxyAnchorSpace> valueDropdownList = new ValueDropdownList<EClothProxyAnchorSpace>();
			((ValueDropdownList<EClothProxyAnchorSpace>)(valueDropdownList)).Add((string)("固定站位"), (EClothProxyAnchorSpace)(0));
			((ValueDropdownList<EClothProxyAnchorSpace>)(valueDropdownList)).Add((string)("跟随角色"), (EClothProxyAnchorSpace)(ExprUtility.Xor((-2097817526), (-2097817525))));
			((ValueDropdownList<EClothProxyAnchorSpace>)(valueDropdownList)).Add((string)("指定骨骼"), (EClothProxyAnchorSpace)(2));
			return valueDropdownList;
		}

		private static ValueDropdownList<MagicaCapsuleCollider.Direction> CapsuleAxisDropdown()
		{
			ValueDropdownList<MagicaCapsuleCollider.Direction> valueDropdownList = new ValueDropdownList<MagicaCapsuleCollider.Direction>();
			((ValueDropdownList<MagicaCapsuleCollider.Direction>)(valueDropdownList)).Add((string)("X轴"), (MagicaCapsuleCollider.Direction)(ExprUtility.Multiply((-1691519837), (0))));
			((ValueDropdownList<MagicaCapsuleCollider.Direction>)(valueDropdownList)).Add((string)("Y轴"), (MagicaCapsuleCollider.Direction)(1));
			((ValueDropdownList<MagicaCapsuleCollider.Direction>)(valueDropdownList)).Add((string)("Z轴"), (MagicaCapsuleCollider.Direction)(2));
			return valueDropdownList;
		}
	}
}
