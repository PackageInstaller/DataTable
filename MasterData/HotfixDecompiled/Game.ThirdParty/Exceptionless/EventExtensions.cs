namespace Exceptionless
{
	public static class EventExtensions
	{
		public static Error GetError(this Event ev, IJsonSerializer serializer = null)
		{
			return ev.GetDataValue<Error>("@error", serializer);
		}

		public static SimpleError GetSimpleError(this Event ev, IJsonSerializer serializer = null)
		{
			return ev.GetDataValue<SimpleError>("@simple_error", serializer);
		}

		public static RequestInfo GetRequestInfo(this Event ev, IJsonSerializer serializer = null)
		{
			return ev.GetDataValue<RequestInfo>("@request", serializer);
		}

		public static EnvironmentInfo GetEnvironmentInfo(this Event ev, IJsonSerializer serializer = null)
		{
			return ev.GetDataValue<EnvironmentInfo>("@environment", serializer);
		}

		public static bool IsCritical(this Event ev)
		{
			if (ev.Tags != null)
			{
				return ev.Tags.Contains("Critical");
			}
			return false;
		}

		public static void MarkAsCritical(this Event ev)
		{
			if (ev.Tags == null)
			{
				ev.Tags = new TagSet();
			}
			ev.Tags.Add("Critical");
		}

		public static bool IsNotFound(this Event ev)
		{
			return ev.Type == "404";
		}

		public static bool IsError(this Event ev)
		{
			return ev.Type == "error";
		}

		public static bool IsLog(this Event ev)
		{
			return ev.Type == "log";
		}

		public static bool IsFeatureUsage(this Event ev)
		{
			return ev.Type == "usage";
		}

		public static bool IsSessionStart(this Event ev)
		{
			return ev.Type == "session";
		}

		public static void AddRequestInfo(this Event ev, RequestInfo request)
		{
			if (request != null)
			{
				ev.Data["@request"] = request;
			}
		}

		public static void SetVersion(this Event ev, string version)
		{
			if (!string.IsNullOrWhiteSpace(version))
			{
				ev.Data["@version"] = version.Trim();
			}
		}

		public static UserInfo GetUserIdentity(this Event ev, IJsonSerializer serializer = null)
		{
			return ev.GetDataValue<UserInfo>("@user", serializer);
		}

		public static void SetUserIdentity(this Event ev, string identity)
		{
			ev.SetUserIdentity(identity, null);
		}

		public static void SetUserIdentity(this Event ev, string identity, string name)
		{
			if (!string.IsNullOrWhiteSpace(identity) || !string.IsNullOrWhiteSpace(name))
			{
				ev.SetUserIdentity(new UserInfo(identity, name));
			}
		}

		public static void SetUserIdentity(this Event ev, UserInfo userInfo)
		{
			if (userInfo != null)
			{
				ev.Data["@user"] = userInfo;
			}
		}

		public static UserDescription GetUserDescription(this Event ev, IJsonSerializer serializer = null)
		{
			return ev.GetDataValue<UserDescription>("@user_description", serializer);
		}

		public static void SetUserDescription(this Event ev, string emailAddress, string description)
		{
			if (!string.IsNullOrWhiteSpace(emailAddress) || !string.IsNullOrWhiteSpace(description))
			{
				ev.Data["@user_description"] = new UserDescription(emailAddress, description);
			}
		}

		public static void SetUserDescription(this Event ev, UserDescription description)
		{
			if (description != null && (!string.IsNullOrWhiteSpace(description.EmailAddress) || !string.IsNullOrWhiteSpace(description.Description)))
			{
				ev.Data["@user_description"] = description;
			}
		}

		public static void SetGeo(this Event ev, string coordinates)
		{
			if (string.IsNullOrWhiteSpace(coordinates))
			{
				ev.Geo = null;
				return;
			}
			if (coordinates.Contains(",") || coordinates.Contains(".") || coordinates.Contains(":"))
			{
				ev.Geo = coordinates;
				return;
			}
			throw new ArgumentException("Must be either lat,lon or an IP address.", "coordinates");
		}

		public static void SetGeo(this Event ev, double latitude, double longitude)
		{
			if (latitude < -90.0 || latitude > 90.0)
			{
				throw new ArgumentOutOfRangeException("latitude", "Must be a valid latitude value between -90.0 and 90.0.");
			}
			if (longitude < -180.0 || longitude > 180.0)
			{
				throw new ArgumentOutOfRangeException("longitude", "Must be a valid longitude value between -180.0 and 180.0.");
			}
			ev.Geo = latitude.ToString("#0.0#######", CultureInfo.InvariantCulture) + "," + longitude.ToString("#0.0#######", CultureInfo.InvariantCulture);
		}

		public static void AddTags(this Event ev, params string[] tags)
		{
			if (tags != null && tags.Length != 0)
			{
				ev.Tags.AddRange(from t in tags
					where !string.IsNullOrWhiteSpace(t)
					select t.Trim());
			}
		}

		public static void SetReferenceId(this Event ev, string referenceId)
		{
			if (!IsValidIdentifier(referenceId))
			{
				throw new ArgumentException("ReferenceId must contain between 8 and 100 alphanumeric or '-' characters.", "referenceId");
			}
			ev.ReferenceId = referenceId;
		}

		public static string GetEventReference(this Event ev, string name)
		{
			if (ev == null || string.IsNullOrEmpty(name))
			{
				return null;
			}
			return ev.Data.GetString($"@ref:{name}");
		}

		public static void SetEventReference(this Event ev, string name, string id)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (!IsValidIdentifier(id) || string.IsNullOrEmpty(id))
			{
				throw new ArgumentException("Id must contain between 8 and 100 alphanumeric or '-' characters.", "id");
			}
			ev.SetProperty($"@ref:{name}", id);
		}

		private static bool IsValidIdentifier(string value)
		{
			if (value == null)
			{
				return true;
			}
			if (value.Length < 8 || value.Length > 100)
			{
				return false;
			}
			return value.IsValidIdentifier();
		}

		public static void SetManualStackingInfo(this Event ev, IDictionary<string, string> signatureData)
		{
			if (signatureData != null && signatureData.Count != 0)
			{
				ev.Data["@stack"] = new ManualStackingInfo(signatureData);
			}
		}

		public static void SetManualStackingInfo(this Event ev, string title, IDictionary<string, string> signatureData)
		{
			if (!string.IsNullOrWhiteSpace(title) && signatureData != null && signatureData.Count != 0)
			{
				ev.Data["@stack"] = new ManualStackingInfo(title, signatureData);
			}
		}

		public static void SetManualStackingKey(this Event ev, string manualStackingKey)
		{
			if (!string.IsNullOrWhiteSpace(manualStackingKey))
			{
				ev.Data["@stack"] = new ManualStackingInfo(null, new Dictionary<string, string> { { "ManualStackingKey", manualStackingKey } });
			}
		}

		public static void SetManualStackingKey(this Event ev, string title, string manualStackingKey)
		{
			if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(manualStackingKey))
			{
				ev.Data["@stack"] = new ManualStackingInfo(title, new Dictionary<string, string> { { "ManualStackingKey", manualStackingKey } });
			}
		}

		public static T GetDataValue<T>(this Event ev, string key, IJsonSerializer serializer = null)
		{
			if (ev == null || string.IsNullOrEmpty(key) || !ev.Data.ContainsKey(key))
			{
				return default;
			}
			try
			{
				return ev.Data.GetValue<T>(key, serializer);
			}
			catch (Exception)
			{
			}
			return default;
		}
	}
}
