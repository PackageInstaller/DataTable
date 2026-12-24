namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public abstract class fsDirectConverter<TModel> : fsDirectConverter
	{
		public override Type ModelType => typeof(TModel);

		public sealed override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			Dictionary<string, fsData> dictionary = new Dictionary<string, fsData>();
			fsResult result = DoSerialize((TModel)instance, dictionary);
			serialized = new fsData(dictionary);
			return result;
		}

		public unsafe sealed override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			fsResult success = fsResult.Success;
			fsResult fsResult2 = (success = (success) + (((fsBaseConverter)(this)).CheckType((fsData)(data), (fsDataType)(1))));
			if (((fsResult*)((nint)(&fsResult2)))->Failed)
			{
				return success;
			}
			TModel model = (TModel)instance;
			success = (success) + (DoDeserialize(((fsData)(data)).AsDictionary, ref model));
			instance = model;
			return success;
		}

		protected abstract fsResult DoSerialize(TModel model, Dictionary<string, fsData> serialized);

		protected abstract fsResult DoDeserialize(Dictionary<string, fsData> data, ref TModel model);
	}
}
