namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	public class fsBBParameterProcessor : fsRecoveryProcessor<BBParameter, MissingBBParameterType>
	{
		public unsafe override void OnBeforeDeserializeAfterInstanceCreation(Type storageType, object instance, ref fsData data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_01bc;
			IL_01bc:
			num = 3;
			goto IL_000c;
			IL_000c:
			Dictionary<string, fsData> dictionary = default;
			Type type = default;
			object obj = default;
			BBParameter bBParameter = default;
			fsSerializer fsSerializer2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((fsData)(data)).IsDictionary)
					{
						num = 6;
						continue;
					}
					goto IL_011a;
				case 4:
					if (dictionary.ContainsKey("_value"))
					{
						return;
					}
					num = 2;
					continue;
				case 1:
					if (((Type)(type)).RTIsAssignableFrom((Type)(obj.GetType())))
					{
						num = 5;
						continue;
					}
					return;
				case 6:
					dictionary = ((fsData)(data)).AsDictionary;
					if (dictionary.Count == 0)
					{
						return;
					}
					num = 4;
					continue;
				case 8:
					bBParameter = instance as BBParameter;
					if (bBParameter != null)
					{
						num = 9;
						continue;
					}
					return;
				case 7:
				{
					type = ((BBParameter)(bBParameter)).varType;
					fsSerializer2 = JSONSerializer.CreateSerializer();
					obj = null;
					fsResult fsResult2 = ((fsSerializer)(fsSerializer2)).TryDeserialize((fsData)(data), (Type)(type), ref *(object*)((UIntPtr)(&obj)));
					if (((fsResult*)((nint)(&fsResult2)))->Succeeded && obj != null)
					{
						num = 1;
						continue;
					}
					return;
				}
				case 2:
					if (dictionary.ContainsKey("_name"))
					{
						return;
					}
					goto IL_011a;
				case 9:
					if (((Type)(bBParameter.GetType())).RTIsGenericType())
					{
						num = 7;
						continue;
					}
					return;
				case 3:
					if (Threader.applicationIsPlaying)
					{
						return;
					}
					num = 0;
					continue;
				case 5:
					{
						((BBParameter)(bBParameter)).value = (obj);
						((fsSerializer)(fsSerializer2)).TrySerialize((Type)(storageType), (instance), out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
						return;
					}
					IL_011a:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((138301912));
			goto IL_01bc;
		}
	}
}
