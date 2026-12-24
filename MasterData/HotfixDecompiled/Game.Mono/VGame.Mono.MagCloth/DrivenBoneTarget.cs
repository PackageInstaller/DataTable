namespace VGame.Mono.MagCloth
{
	[Serializable]
	public class DrivenBoneTarget
	{
		public Transform bone;

		public bool drivePosition = (byte)(1) != 0;

		public bool driveRotation;

		public bool driveScale;

		public Vector3 restLocalPosition;

		public Vector3 positionOffset;

		public Quaternion restLocalRotation = Quaternion.identity;

		public Quaternion rotationOffset = Quaternion.identity;

		public Vector3 restLocalScale = Vector3.one;

		public Vector3 scaleOffset;
	}
}
