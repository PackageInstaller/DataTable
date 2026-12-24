namespace Exceptionless.Submission
{
	public class DefaultSubmissionClient : ISubmissionClient, IDisposable
	{
		private readonly Lazy<HttpClient> _client;

		public DefaultSubmissionClient(ExceptionlessConfiguration config)
		{
			DefaultSubmissionClient defaultSubmissionClient = this;
			_client = new Lazy<HttpClient>(() => defaultSubmissionClient.CreateHttpClient(config));
		}

		public async Task<SubmissionResponse> PostEventsAsync(IEnumerable<Event> events, ExceptionlessConfiguration config, IJsonSerializer serializer)
		{
			if (!config.IsValid)
			{
				return SubmissionResponse.InvalidClientConfig500;
			}
			List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
			foreach (Event @event in events)
			{
				Dictionary<string, string> item = new Dictionary<string, string>
				{
					{ "message", @event.Message },
					{
						"date",
						@event.Date.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fffK")
					}
				};
				list.Add(item);
			}
			string text = serializer.Serialize(list);
			string requestUri = $"{GetServiceEndPoint(config)}/events";
			HttpResponseMessage response;
			try
			{
				HttpContent httpContent = new StringContent(text, Encoding.UTF8, "application/json");
				if (text.Length > 4096)
				{
					httpContent = new GzipContent(httpContent);
				}
				_client.Value.AddAuthorizationHeader(config.ApiKey);
				response = await _client.Value.PostAsync(requestUri, httpContent).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception exception)
			{
				return new SubmissionResponse(500, null, exception);
			}
			if (int.TryParse(GetSettingsVersionHeader(response.Headers), out var result))
			{
				await SettingsManager.CheckVersionAsync(result, config).ConfigureAwait(continueOnCapturedContext: false);
			}
			string text2 = await GetResponseMessageAsync(response).ConfigureAwait(continueOnCapturedContext: false);
			if (response.StatusCode == HttpStatusCode.OK && "OK".Equals(text2, StringComparison.OrdinalIgnoreCase))
			{
				return SubmissionResponse.Ok200;
			}
			return new SubmissionResponse((int)response.StatusCode, text2);
		}

		public async Task<SubmissionResponse> PostUserDescriptionAsync(string referenceId, UserDescription description, ExceptionlessConfiguration config, IJsonSerializer serializer)
		{
			if (!config.IsValid)
			{
				return SubmissionResponse.InvalidClientConfig500;
			}
			string text = serializer.Serialize(description);
			string requestUri = $"{GetServiceEndPoint(config)}/events/by-ref/{referenceId}/user-description";
			HttpResponseMessage response;
			try
			{
				HttpContent httpContent = new StringContent(text, Encoding.UTF8, "application/json");
				if (text.Length > 4096)
				{
					httpContent = new GzipContent(httpContent);
				}
				_client.Value.AddAuthorizationHeader(config.ApiKey);
				response = await _client.Value.PostAsync(requestUri, httpContent).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception exception)
			{
				return new SubmissionResponse(500, null, exception);
			}
			if (int.TryParse(GetSettingsVersionHeader(response.Headers), out var result))
			{
				await SettingsManager.CheckVersionAsync(result, config).ConfigureAwait(continueOnCapturedContext: false);
			}
			string text2 = await GetResponseMessageAsync(response).ConfigureAwait(continueOnCapturedContext: false);
			if (response.StatusCode == HttpStatusCode.OK && "OK".Equals(text2, StringComparison.OrdinalIgnoreCase))
			{
				return SubmissionResponse.Ok200;
			}
			return new SubmissionResponse((int)response.StatusCode, text2);
		}

		public async Task<SettingsResponse> GetSettingsAsync(ExceptionlessConfiguration config, int version, IJsonSerializer serializer)
		{
			if (!config.IsValid)
			{
				return SettingsResponse.InvalidClientConfig;
			}
			string requestUri = $"{GetConfigServiceEndPoint(config)}/projects/config?v={version.ToString(CultureInfo.InvariantCulture)}";
			HttpResponseMessage httpResponseMessage;
			try
			{
				_client.Value.AddAuthorizationHeader(config.ApiKey);
				httpResponseMessage = await _client.Value.GetAsync(requestUri).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception exception)
			{
				string message = "Unable to retrieve configuration settings. Exception: " + exception.GetMessage();
				return new SettingsResponse(success: false, null, -1, null, message);
			}
			if (httpResponseMessage != null && httpResponseMessage.StatusCode == HttpStatusCode.NotModified)
			{
				return SettingsResponse.NotModified;
			}
			if (httpResponseMessage == null || httpResponseMessage.StatusCode != HttpStatusCode.OK)
			{
				return new SettingsResponse(success: false, null, -1, null, "Unable to retrieve configuration settings: " + await GetResponseMessageAsync(httpResponseMessage).ConfigureAwait(continueOnCapturedContext: false));
			}
			string text = await GetResponseTextAsync(httpResponseMessage).ConfigureAwait(continueOnCapturedContext: false);
			if (string.IsNullOrWhiteSpace(text))
			{
				return SettingsResponse.InvalidConfig;
			}
			ClientConfiguration clientConfiguration = serializer.Deserialize<ClientConfiguration>(text);
			return new SettingsResponse(success: true, clientConfiguration.Settings, clientConfiguration.Version);
		}

		public async Task SendHeartbeatAsync(string sessionIdOrUserId, bool closeSession, ExceptionlessConfiguration config)
		{
			if (!config.IsValid)
			{
				return;
			}
			string requestUri = $"{GetHeartbeatServiceEndPoint(config)}/events/session/heartbeat?id={sessionIdOrUserId}&close={closeSession.ToString(CultureInfo.InvariantCulture)}";
			try
			{
				_client.Value.AddAuthorizationHeader(config.ApiKey);
				await _client.Value.GetAsync(requestUri).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception exception)
			{
				config.Resolver.GetLog().Error("Error submitting heartbeat: " + exception.GetMessage());
			}
		}

		protected virtual HttpClient CreateHttpClient(ExceptionlessConfiguration config)
		{
			HttpClientHandler httpClientHandler = new HttpClientHandler();
			try
			{
				httpClientHandler.UseDefaultCredentials = true;
			}
			catch (PlatformNotSupportedException)
			{
			}
			Func<CertificateData, bool> callback = config.ServerCertificateValidationCallback;
			if (callback != null)
			{
				httpClientHandler.ServerCertificateCustomValidationCallback = (HttpRequestMessage m, X509Certificate2 c, X509Chain ch, SslPolicyErrors p) => Validate(m, c, ch, p, callback);
			}
			if (httpClientHandler.SupportsAutomaticDecompression)
			{
				httpClientHandler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
			}
			if (httpClientHandler.SupportsRedirectConfiguration)
			{
				httpClientHandler.AllowAutoRedirect = true;
			}
			if (httpClientHandler.SupportsProxy && config.Proxy != null)
			{
				httpClientHandler.Proxy = config.Proxy;
			}
			HttpClient httpClient = new HttpClient(httpClientHandler, disposeHandler: true);
			httpClient.DefaultRequestHeaders.ConnectionClose = true;
			httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
			httpClient.DefaultRequestHeaders.ExpectContinue = false;
			httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(config.UserAgent);
			return httpClient;
		}

		private static bool Validate(HttpRequestMessage httpRequestMessage, X509Certificate2 certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors, Func<CertificateData, bool> callback)
		{
			CertificateData arg = new CertificateData(httpRequestMessage, certificate, chain, sslPolicyErrors);
			return callback(arg);
		}

		private async Task<string> GetResponseMessageAsync(HttpResponseMessage response)
		{
			if (response == null || response.IsSuccessStatusCode)
			{
				return null;
			}
			int statusCode = (int)response.StatusCode;
			switch (statusCode)
			{
			case 401:
				return "401 Unauthorized.";
			case 404:
				return "404 Page not found.";
			default:
			{
				string text = await GetResponseTextAsync(response).ConfigureAwait(continueOnCapturedContext: false);
				string text2 = ((text.Length < 500) ? text : "");
				text.Trim().StartsWith("{");
				return (!string.IsNullOrEmpty(text2)) ? text2 : (statusCode.ToString(CultureInfo.InvariantCulture) + " " + response.ReasonPhrase);
			}
			}
		}

		private async Task<string> GetResponseTextAsync(HttpResponseMessage response)
		{
			try
			{
				return await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
			return null;
		}

		private string GetSettingsVersionHeader(HttpResponseHeaders headers)
		{
			if (headers != null && headers.TryGetValues("X-Exceptionless-ConfigVersion", out var values))
			{
				return values.FirstOrDefault();
			}
			return null;
		}

		private Uri GetServiceEndPoint(ExceptionlessConfiguration config)
		{
			UriBuilder uriBuilder = new UriBuilder(config.ServerUrl);
			uriBuilder.Path += (uriBuilder.Path.EndsWith("/") ? "api/v2" : "/api/v2");
			if (uriBuilder.Scheme == "https" && uriBuilder.Port == 80 && !uriBuilder.Host.Contains("local"))
			{
				uriBuilder.Port = 443;
			}
			return uriBuilder.Uri;
		}

		private Uri GetConfigServiceEndPoint(ExceptionlessConfiguration config)
		{
			UriBuilder uriBuilder = new UriBuilder(config.ConfigServerUrl);
			uriBuilder.Path += (uriBuilder.Path.EndsWith("/") ? "api/v2" : "/api/v2");
			if (uriBuilder.Scheme == "https" && uriBuilder.Port == 80 && !uriBuilder.Host.Contains("local"))
			{
				uriBuilder.Port = 443;
			}
			return uriBuilder.Uri;
		}

		private Uri GetHeartbeatServiceEndPoint(ExceptionlessConfiguration config)
		{
			UriBuilder uriBuilder = new UriBuilder(config.HeartbeatServerUrl);
			uriBuilder.Path += (uriBuilder.Path.EndsWith("/") ? "api/v2" : "/api/v2");
			if (uriBuilder.Scheme == "https" && uriBuilder.Port == 80 && !uriBuilder.Host.Contains("local"))
			{
				uriBuilder.Port = 443;
			}
			return uriBuilder.Uri;
		}

		public void Dispose()
		{
			if (_client.IsValueCreated)
			{
				_client.Value.Dispose();
			}
		}
	}
}
