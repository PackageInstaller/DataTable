namespace Game.Base.UniScript.TL
{
	public interface ITransform
	{
		TSQuaternion Rotation { get; }

		TSVector Position { get; }

		TSVector LocalScale { get; }

		TSVector TransformPoint(TSVector p);

		TSVector InverseTransformPoint(TSVector p);
	}
}
