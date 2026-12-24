namespace VGame.Mono.Graphics
{
	[Serializable]
	public abstract class MaterialClipBaseData
	{
		public bool OnlyUseAdvance = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public abstract string DisplayName { get; }

		public virtual bool UsesMaterialTypes => (byte)(1) != 0;

		public abstract EffectOverrideGroupBase CreateOverride(CharMaterialController controller, HashSet<CharMaterialController.MaterialType> materialTypes, float normalizedTime);

		public abstract void Evaluate(CharMaterialController controller, EffectOverrideGroupBase group, float normalizedTime);

		public abstract bool GetEffectEnabled(CharMaterialController controller);

		public abstract void SetEffectEnabled(CharMaterialController controller, bool enabled);

		public abstract bool GetOnlyUseAdvance(CharMaterialController controller);

		public abstract void SetOnlyUseAdvance(CharMaterialController controller, bool enabled);

		public virtual void SetGlobal(CharMaterialController controller, float normalizedTime)
		{
		}

		public virtual object GetGlobal(CharMaterialController controller)
		{
			return null;
		}

		public virtual void RestoreGlobal(CharMaterialController controller, object snapshot)
		{
		}

		public abstract MaterialClipBaseData Clone();
	}
}
