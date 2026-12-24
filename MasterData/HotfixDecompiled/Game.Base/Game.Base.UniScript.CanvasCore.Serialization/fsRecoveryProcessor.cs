namespace Game.Base.UniScript.CanvasCore.Serialization
{
	public class fsRecoveryProcessor<TCanProcess, TMissing> : fsObjectProcessor where TMissing : TCanProcess, IMissingRecoverable
	{
		private const string FIELD_NAME_TYPE = "_missingType";

		private const string FIELD_NAME_TYPE_NAME = "_missingTypeName";

		private const string FIELD_NAME_STATE = "_recoveryState";

		public override bool CanProcess(Type type)
		{
			return ((Type)(typeof(TCanProcess))).RTIsAssignableFrom((Type)(type));
		}

		public override void OnBeforeDeserialize(Type storageType, ref fsData data)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((0x73C8670A ^ 1902191051));
			}
			if (Threader.applicationIsPlaying || !((fsData)(data)).IsDictionary)
			{
				return;
			}
			Dictionary<string, fsData> json = ((fsData)(data)).AsDictionary;
			if (!json.TryGetValue("$type", out var value))
			{
				return;
			}
			Type type = TypeIdResolver.GetTypeById((Type)(storageType), (((ushort)((fsData)(value)).AsInt64)));
			if (type == null)
			{
				long i = ((fsData)(value)).AsInt64;
				string str = fsJsonPrinter.PrettyJson((fsData)(data));
				Dictionary<string, fsData> dictionary = json;
				fsData value2 = new fsData(i);
				if (TraceRt.On)
				{
					TraceRt.WS((499296995));
				}
				dictionary["_missingType"] = value2;
				if (json.TryGetValue("$typename", out var value3))
				{
					Dictionary<string, fsData> dictionary2 = json;
					fsData value4 = new fsData(((fsData)(value3)).AsString);
					if (TraceRt.On)
					{
						TraceRt.WS((415480137));
					}
					dictionary2["_missingTypeName"] = value4;
				}
				Dictionary<string, fsData> dictionary3 = json;
				fsData value5 = new fsData(str);
				if (TraceRt.On)
				{
					TraceRt.WS((45097535));
				}
				dictionary3["_recoveryState"] = value5;
				Dictionary<string, fsData> dictionary4 = json;
				fsData value6 = new fsData(TypeIdResolver.GetIdByType((Type)(storageType), (Type)(typeof(TMissing))));
				if (TraceRt.On)
				{
					TraceRt.WS((311527117));
				}
				dictionary4["$type"] = value6;
			}
			if (type == typeof(TMissing) && json.TryGetValue("_missingType", out var value7) && TypeIdResolver.GetTypeById((Type)(storageType), (((ushort)((fsData)(value7)).AsInt64))) != null)
			{
				Dictionary<string, fsData> dictionary5 = ((fsData)(fsJsonParser.Parse((string)(((fsData)(json["_recoveryState"])).AsString)))).AsDictionary;
				json = ((IEnumerable<KeyValuePair<string, fsData>>)(((IEnumerable<KeyValuePair<string, fsData>>)(json)).Concat((IEnumerable<KeyValuePair<string, fsData>>)(((IEnumerable<KeyValuePair<string, fsData>>)(dictionary5)).Where((Func<KeyValuePair<string, fsData>, bool>)((Func<KeyValuePair<string, fsData>, bool>)((KeyValuePair<string, fsData> kvp) => (json.ContainsKey(kvp.Key) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))))))))).ToDictionary((Func<KeyValuePair<string, fsData>, string>)((Func<KeyValuePair<string, fsData>, string>)((KeyValuePair<string, fsData> c) => c.Key)), (Func<KeyValuePair<string, fsData>, fsData>)((Func<KeyValuePair<string, fsData>, fsData>)((KeyValuePair<string, fsData> c) => c.Value)));
				Dictionary<string, fsData> dictionary6 = json;
				fsData value8 = new fsData((ushort)((fsData)(json["_missingType"])).AsInt64);
				if (TraceRt.On)
				{
					TraceRt.WS((212060930));
				}
				dictionary6["$type"] = value8;
				data = new fsData(json);
			}
		}
	}
}
