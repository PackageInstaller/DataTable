namespace Game.Base.UniScript.TL
{
	[MemoryPackable(GenerateType.NoGenerate)]
	public interface IActor : IEquatable<IActor>, ITransform
	{
		IUniAgent Agent { get; }

		int ConfigId { get; set; }

		void Dispose();

		void LoadRef();

		string Name();

		TimelineGroup.ActorReferenceMode ReferenceMode();

		ITransform Parent();

		void SetHost(bool value);

		bool GetHostState();

		IActor GetOtherContext(int configID, bool bEnemy, bool bGeneral, int idx);
	}
}
