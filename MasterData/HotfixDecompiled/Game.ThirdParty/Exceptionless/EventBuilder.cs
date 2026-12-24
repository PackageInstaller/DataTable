namespace Exceptionless
{
	public class EventBuilder
	{
		public ContextData PluginContextData { get; private set; }

		public ExceptionlessClient Client { get; set; }

		public Event Target { get; private set; }

		public EventBuilder(Event ev, ExceptionlessClient client = null, ContextData pluginContextData = null)
		{
			Client = client ?? ExceptionlessClient.Default;
			Target = ev;
			PluginContextData = pluginContextData ?? new ContextData();
		}

		public EventBuilder SetType(string type)
		{
			Target.Type = type;
			return this;
		}

		public EventBuilder SetSource(string source)
		{
			Target.Source = source;
			return this;
		}

		public EventBuilder SetReferenceId(string referenceId)
		{
			Target.SetReferenceId(referenceId);
			return this;
		}

		public EventBuilder SetEventReference(string name, string id)
		{
			Target.SetEventReference(name, id);
			return this;
		}

		public EventBuilder SetMessage(string message)
		{
			Target.Message = message;
			return this;
		}

		public EventBuilder SetException(Exception ex)
		{
			PluginContextData.SetException(ex);
			return this;
		}

		public EventBuilder SetGeo(string coordinates)
		{
			Target.SetGeo(coordinates);
			return this;
		}

		public EventBuilder SetGeo(double latitude, double longitude)
		{
			Target.SetGeo(latitude, longitude);
			return this;
		}

		public EventBuilder SetValue(decimal value)
		{
			Target.Value = value;
			return this;
		}

		public EventBuilder AddTags(params string[] tags)
		{
			Target.AddTags(tags);
			return this;
		}

		public EventBuilder SetProperty(string name, object value, int? maxDepth = null, ICollection<string> excludedPropertyNames = null, bool ignoreSerializationErrors = false)
		{
			if (value != null)
			{
				Target.AddObject(value, name, maxDepth, excludedPropertyNames, ignoreSerializationErrors);
			}
			return this;
		}

		public EventBuilder AddObject(object data, string name = null, int? maxDepth = null, ICollection<string> excludedPropertyNames = null, bool ignoreSerializationErrors = false)
		{
			if (data != null)
			{
				Target.AddObject(data, name, maxDepth, excludedPropertyNames, ignoreSerializationErrors);
			}
			return this;
		}

		public EventBuilder MarkAsCritical()
		{
			Target.MarkAsCritical();
			return this;
		}

		public void Submit()
		{
			Client.SubmitEvent(Target, PluginContextData);
		}
	}
}
