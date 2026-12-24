public static class NativeGallery
{
	public struct ImageProperties(int width, int height, string mimeType, ImageOrientation orientation)
	{
		public readonly int width = width;

		public readonly int height = height;

		public readonly string mimeType = mimeType;

		public readonly ImageOrientation orientation = orientation;
	}

	public struct VideoProperties(int width, int height, long duration, float rotation)
	{
		public readonly int width = width;

		public readonly int height = height;

		public readonly long duration = duration;

		public readonly float rotation = rotation;
	}

	public enum PermissionType
	{
		Read,
		Write
	}

	public enum Permission
	{
		Denied,
		Granted,
		ShouldAsk
	}

	[Flags]
	public enum MediaType
	{
		Image = 1,
		Video = 2,
		Audio = 4
	}

	public enum ImageOrientation
	{
		Unknown = -1,
		Normal,
		Rotate90,
		Rotate180,
		Rotate270,
		FlipHorizontal,
		Transpose,
		FlipVertical,
		Transverse
	}

	public delegate void PermissionCallback(Permission permission);

	public delegate void MediaSaveCallback(bool success, string path);

	public delegate void MediaPickCallback(string path);

	public delegate void MediaPickMultipleCallback(string[] paths);

	private static AndroidJavaClass m_ajc;

	private static AndroidJavaObject m_context;

	private static string m_temporaryImagePath;

	private static string m_selectedMediaPath;

	private const bool PermissionFreeMode = true;

	private static AndroidJavaClass AJC
	{
		get
		{
			if (m_ajc == null)
			{
				m_ajc = new AndroidJavaClass("com.yasirkula.unity.NativeGallery");
			}
			return m_ajc;
		}
	}

	private static AndroidJavaObject Context
	{
		get
		{
			if (m_context == null)
			{
				using AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				m_context = androidJavaObject.GetStatic<AndroidJavaObject>("currentActivity");
			}
			return m_context;
		}
	}

	private static string TemporaryImagePath
	{
		get
		{
			if (m_temporaryImagePath == null)
			{
				m_temporaryImagePath = Path.Combine(Application.temporaryCachePath, "tmpImg");
				Directory.CreateDirectory(Application.temporaryCachePath);
			}
			return m_temporaryImagePath;
		}
	}

	private static string SelectedMediaPath
	{
		get
		{
			if (m_selectedMediaPath == null)
			{
				m_selectedMediaPath = Path.Combine(Application.temporaryCachePath, "pickedMedia");
				Directory.CreateDirectory(Application.temporaryCachePath);
			}
			return m_selectedMediaPath;
		}
	}

	public static bool CheckPermission(PermissionType permissionType, MediaType mediaTypes)
	{
		return AJC.CallStatic<int>("CheckPermission", new object[3]
		{
			Context,
			permissionType == PermissionType.Read,
			(int)mediaTypes
		}) == 1;
	}

	public static void RequestPermissionAsync(PermissionCallback callback, PermissionType permissionType, MediaType mediaTypes)
	{
		NGPermissionCallbackAndroid nGPermissionCallbackAndroid = new NGPermissionCallbackAndroid(callback);
		AJC.CallStatic("RequestPermission", Context, nGPermissionCallbackAndroid, permissionType == PermissionType.Read, (int)mediaTypes);
	}

	public static Task<Permission> RequestPermissionAsync(PermissionType permissionType, MediaType mediaTypes)
	{
		TaskCompletionSource<Permission> tcs = new TaskCompletionSource<Permission>();
		RequestPermissionAsync((Permission permission) =>
		{
			tcs.SetResult(permission);
		}, permissionType, mediaTypes);
		return tcs.Task;
	}

	private static Permission ProcessPermission(Permission permission)
	{
		if (permission != (Permission)3)
		{
			return permission;
		}
		return Permission.Granted;
	}

	private static void TryExtendLimitedAccessPermission()
	{
		IsMediaPickerBusy();
	}

	public static void OpenSettings()
	{
		AJC.CallStatic("OpenSettings", Context);
	}

	public static void SaveImageToGallery(byte[] mediaBytes, string album, string filename, MediaSaveCallback callback = null)
	{
		SaveToGallery(mediaBytes, album, filename, MediaType.Image, callback);
	}

	public static void SaveImageToGallery(string existingMediaPath, string album, string filename, MediaSaveCallback callback = null)
	{
		SaveToGallery(existingMediaPath, album, filename, MediaType.Image, callback);
	}

	public static void SaveImageToGallery(Texture2D image, string album, string filename, MediaSaveCallback callback = null)
	{
		if (image == null)
		{
			throw new ArgumentException("Parameter 'image' is null!");
		}
		if (filename.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) || filename.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
		{
			SaveToGallery(GetTextureBytes(image, isJpeg: true), album, filename, MediaType.Image, callback);
		}
		else if (filename.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
		{
			SaveToGallery(GetTextureBytes(image, isJpeg: false), album, filename, MediaType.Image, callback);
		}
		else
		{
			SaveToGallery(GetTextureBytes(image, isJpeg: false), album, filename + ".png", MediaType.Image, callback);
		}
	}

	public static void SaveVideoToGallery(byte[] mediaBytes, string album, string filename, MediaSaveCallback callback = null)
	{
		SaveToGallery(mediaBytes, album, filename, MediaType.Video, callback);
	}

	public static void SaveVideoToGallery(string existingMediaPath, string album, string filename, MediaSaveCallback callback = null)
	{
		SaveToGallery(existingMediaPath, album, filename, MediaType.Video, callback);
	}

	private static void SaveAudioToGallery(byte[] mediaBytes, string album, string filename, MediaSaveCallback callback = null)
	{
		SaveToGallery(mediaBytes, album, filename, MediaType.Audio, callback);
	}

	private static void SaveAudioToGallery(string existingMediaPath, string album, string filename, MediaSaveCallback callback = null)
	{
		SaveToGallery(existingMediaPath, album, filename, MediaType.Audio, callback);
	}

	public static bool CanSelectMultipleFilesFromGallery()
	{
		return AJC.CallStatic<bool>("CanSelectMultipleMedia", Array.Empty<object>());
	}

	public static bool CanSelectMultipleMediaTypesFromGallery()
	{
		return AJC.CallStatic<bool>("CanSelectMultipleMediaTypes", Array.Empty<object>());
	}

	public static void GetImageFromGallery(MediaPickCallback callback, string title = "", string mime = "image/*")
	{
		GetMediaFromGallery(callback, MediaType.Image, mime, title);
	}

	public static void GetVideoFromGallery(MediaPickCallback callback, string title = "", string mime = "video/*")
	{
		GetMediaFromGallery(callback, MediaType.Video, mime, title);
	}

	public static void GetAudioFromGallery(MediaPickCallback callback, string title = "", string mime = "audio/*")
	{
		GetMediaFromGallery(callback, MediaType.Audio, mime, title);
	}

	public static void GetMixedMediaFromGallery(MediaPickCallback callback, MediaType mediaTypes, string title = "")
	{
		GetMediaFromGallery(callback, mediaTypes, "*/*", title);
	}

	public static void GetImagesFromGallery(MediaPickMultipleCallback callback, string title = "", string mime = "image/*")
	{
		GetMultipleMediaFromGallery(callback, MediaType.Image, mime, title);
	}

	public static void GetVideosFromGallery(MediaPickMultipleCallback callback, string title = "", string mime = "video/*")
	{
		GetMultipleMediaFromGallery(callback, MediaType.Video, mime, title);
	}

	public static void GetAudiosFromGallery(MediaPickMultipleCallback callback, string title = "", string mime = "audio/*")
	{
		GetMultipleMediaFromGallery(callback, MediaType.Audio, mime, title);
	}

	public static void GetMixedMediasFromGallery(MediaPickMultipleCallback callback, MediaType mediaTypes, string title = "")
	{
		GetMultipleMediaFromGallery(callback, mediaTypes, "*/*", title);
	}

	public static bool IsMediaPickerBusy()
	{
		return false;
	}

	public static MediaType GetMediaTypeOfFile(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return (MediaType)0;
		}
		string text = Path.GetExtension(path);
		if (string.IsNullOrEmpty(text))
		{
			return (MediaType)0;
		}
		if (text[0] == '.')
		{
			if (text.Length == 1)
			{
				return (MediaType)0;
			}
			text = text.Substring(1);
		}
		string text2 = AJC.CallStatic<string>("GetMimeTypeFromExtension", new object[1] { text.ToLowerInvariant() });
		if (string.IsNullOrEmpty(text2))
		{
			return (MediaType)0;
		}
		if (text2.StartsWith("image/"))
		{
			return MediaType.Image;
		}
		if (text2.StartsWith("video/"))
		{
			return MediaType.Video;
		}
		if (text2.StartsWith("audio/"))
		{
			return MediaType.Audio;
		}
		return (MediaType)0;
	}

	private static void SaveToGallery(byte[] mediaBytes, string album, string filename, MediaType mediaType, MediaSaveCallback callback)
	{
		if (mediaBytes == null || mediaBytes.Length == 0)
		{
			throw new ArgumentException("Parameter 'mediaBytes' is null or empty!");
		}
		if (album == null || album.Length == 0)
		{
			throw new ArgumentException("Parameter 'album' is null or empty!");
		}
		if (filename == null || filename.Length == 0)
		{
			throw new ArgumentException("Parameter 'filename' is null or empty!");
		}
		if (string.IsNullOrEmpty(Path.GetExtension(filename)))
		{
			UnityEngine.Debug.LogWarning("'filename' doesn't have an extension, this might result in unexpected behaviour!");
		}
		RequestPermissionAsync((Permission permission) =>
		{
			if (permission != Permission.Granted)
			{
				callback?.Invoke(success: false, null);
			}
			else
			{
				string temporarySavePath = GetTemporarySavePath(filename);
				File.WriteAllBytes(temporarySavePath, mediaBytes);
				SaveToGalleryInternal(temporarySavePath, album, mediaType, callback);
			}
		}, PermissionType.Write, mediaType);
	}

	private static void SaveToGallery(string existingMediaPath, string album, string filename, MediaType mediaType, MediaSaveCallback callback)
	{
		if (!File.Exists(existingMediaPath))
		{
			throw new FileNotFoundException("File not found at " + existingMediaPath);
		}
		if (album == null || album.Length == 0)
		{
			throw new ArgumentException("Parameter 'album' is null or empty!");
		}
		if (filename == null || filename.Length == 0)
		{
			throw new ArgumentException("Parameter 'filename' is null or empty!");
		}
		if (string.IsNullOrEmpty(Path.GetExtension(filename)))
		{
			string extension = Path.GetExtension(existingMediaPath);
			if (string.IsNullOrEmpty(extension))
			{
				UnityEngine.Debug.LogWarning("'filename' doesn't have an extension, this might result in unexpected behaviour!");
			}
			else
			{
				filename += extension;
			}
		}
		RequestPermissionAsync((Permission permission) =>
		{
			if (permission != Permission.Granted)
			{
				callback?.Invoke(success: false, null);
			}
			else
			{
				string temporarySavePath = GetTemporarySavePath(filename);
				File.Copy(existingMediaPath, temporarySavePath, overwrite: true);
				SaveToGalleryInternal(temporarySavePath, album, mediaType, callback);
			}
		}, PermissionType.Write, mediaType);
	}

	private static void SaveToGalleryInternal(string path, string album, MediaType mediaType, MediaSaveCallback callback)
	{
		string text = AJC.CallStatic<string>("SaveMedia", new object[4]
		{
			Context,
			(int)mediaType,
			path,
			album
		});
		File.Delete(path);
		callback?.Invoke(!string.IsNullOrEmpty(text), text);
	}

	private static string GetTemporarySavePath(string filename)
	{
		string text = Path.Combine(Application.persistentDataPath, "NGallery");
		Directory.CreateDirectory(text);
		return Path.Combine(text, filename);
	}

	private static void GetMediaFromGallery(MediaPickCallback callback, MediaType mediaType, string mime, string title)
	{
		RequestPermissionAsync((Permission permission) =>
		{
			if (permission != Permission.Granted || IsMediaPickerBusy())
			{
				callback?.Invoke(null);
			}
			else
			{
				AJC.CallStatic("PickMedia", Context, new NGMediaReceiveCallbackAndroid(callback, null), (int)mediaType, false, SelectedMediaPath, mime, title);
			}
		}, PermissionType.Read, mediaType);
	}

	private static void GetMultipleMediaFromGallery(MediaPickMultipleCallback callback, MediaType mediaType, string mime, string title)
	{
		RequestPermissionAsync((Permission permission) =>
		{
			if (permission != Permission.Granted || IsMediaPickerBusy())
			{
				callback?.Invoke(null);
			}
			else if (CanSelectMultipleFilesFromGallery())
			{
				AJC.CallStatic("PickMedia", Context, new NGMediaReceiveCallbackAndroid(null, callback), (int)mediaType, true, SelectedMediaPath, mime, title);
			}
			else if (callback != null)
			{
				callback(null);
			}
		}, PermissionType.Read, mediaType);
	}

	private static byte[] GetTextureBytes(Texture2D texture, bool isJpeg)
	{
		try
		{
			return isJpeg ? texture.EncodeToJPG(100) : texture.EncodeToPNG();
		}
		catch (UnityException)
		{
			return GetTextureBytesFromCopy(texture, isJpeg);
		}
		catch (ArgumentException)
		{
			return GetTextureBytesFromCopy(texture, isJpeg);
		}
	}

	private static byte[] GetTextureBytesFromCopy(Texture2D texture, bool isJpeg)
	{
		UnityEngine.Debug.LogWarning("Saving non-readable textures is slower than saving readable textures");
		Texture2D texture2D = null;
		RenderTexture temporary = RenderTexture.GetTemporary(texture.width, texture.height);
		RenderTexture active = RenderTexture.active;
		try
		{
			Graphics.Blit(texture, temporary);
			RenderTexture.active = temporary;
			texture2D = new Texture2D(texture.width, texture.height, isJpeg ? TextureFormat.RGB24 : TextureFormat.RGBA32, mipChain: false);
			texture2D.ReadPixels(new Rect(0f, 0f, texture.width, texture.height), 0, 0, recalculateMipMaps: false);
			texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: false);
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
			UnityEngine.Object.DestroyImmediate(texture2D);
			return null;
		}
		finally
		{
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
		}
		try
		{
			return isJpeg ? texture2D.EncodeToJPG(100) : texture2D.EncodeToPNG();
		}
		catch (Exception exception2)
		{
			UnityEngine.Debug.LogException(exception2);
			return null;
		}
		finally
		{
			UnityEngine.Object.DestroyImmediate(texture2D);
		}
	}

	private static async Task<T> TryCallNativeAndroidFunctionOnSeparateThread<T>(Func<T> function)
	{
		T result = default;
		bool hasResult = false;
		await Task.Run(() =>
		{
			if (AndroidJNI.AttachCurrentThread() != 0)
			{
				UnityEngine.Debug.LogWarning("Couldn't attach JNI thread, calling native function on the main thread");
				return;
			}
			try
			{
				result = function();
				hasResult = true;
			}
			finally
			{
				AndroidJNI.DetachCurrentThread();
			}
		});
		return hasResult ? result : function();
	}

	public static Texture2D LoadImageAtPath(string imagePath, int maxSize = -1, bool markTextureNonReadable = true, bool generateMipmaps = true, bool linearColorSpace = false)
	{
		if (string.IsNullOrEmpty(imagePath))
		{
			throw new ArgumentException("Parameter 'imagePath' is null or empty!");
		}
		if (!File.Exists(imagePath))
		{
			throw new FileNotFoundException("File not found at " + imagePath);
		}
		if (maxSize <= 0)
		{
			maxSize = SystemInfo.maxTextureSize;
		}
		string text = AJC.CallStatic<string>("LoadImageAtPath", new object[4] { Context, imagePath, TemporaryImagePath, maxSize });
		string text2 = Path.GetExtension(imagePath).ToLowerInvariant();
		TextureFormat textureFormat = ((text2 == ".jpg" || text2 == ".jpeg") ? TextureFormat.RGB24 : TextureFormat.RGBA32);
		Texture2D texture2D = new Texture2D(2, 2, textureFormat, generateMipmaps, linearColorSpace);
		try
		{
			if (!texture2D.LoadImage(File.ReadAllBytes(text), markTextureNonReadable))
			{
				UnityEngine.Debug.LogWarning("Couldn't load image at path: " + text);
				UnityEngine.Object.DestroyImmediate(texture2D);
				return null;
			}
			return texture2D;
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
			UnityEngine.Object.DestroyImmediate(texture2D);
			return null;
		}
		finally
		{
			if (text != imagePath)
			{
				try
				{
					File.Delete(text);
				}
				catch
				{
				}
			}
		}
	}

	public static async Task<Texture2D> LoadImageAtPathAsync(string imagePath, int maxSize = -1, bool markTextureNonReadable = true)
	{
		if (string.IsNullOrEmpty(imagePath))
		{
			throw new ArgumentException("Parameter 'imagePath' is null or empty!");
		}
		if (!File.Exists(imagePath))
		{
			throw new FileNotFoundException("File not found at " + imagePath);
		}
		if (maxSize <= 0)
		{
			maxSize = SystemInfo.maxTextureSize;
		}
		string temporaryImagePath = TemporaryImagePath;
		string loadPath = await TryCallNativeAndroidFunctionOnSeparateThread(() => AJC.CallStatic<string>("LoadImageAtPath", new object[4] { Context, imagePath, temporaryImagePath, maxSize }));
		Texture2D result = null;
		using (UnityWebRequest www = UnityWebRequestTexture.GetTexture("file://" + loadPath, markTextureNonReadable))
		{
			UnityWebRequestAsyncOperation asyncOperation = www.SendWebRequest();
			while (!asyncOperation.isDone)
			{
				await Task.Yield();
			}
			if (www.result != UnityWebRequest.Result.Success)
			{
				UnityEngine.Debug.LogWarning("Couldn't use UnityWebRequest to load image, falling back to LoadImage: " + www.error);
			}
			else
			{
				result = DownloadHandlerTexture.GetContent(www);
			}
		}
		if (!result)
		{
			string text = Path.GetExtension(imagePath).ToLowerInvariant();
			TextureFormat textureFormat = ((text == ".jpg" || text == ".jpeg") ? TextureFormat.RGB24 : TextureFormat.RGBA32);
			result = new Texture2D(2, 2, textureFormat, mipChain: true, linear: false);
			try
			{
				if (!result.LoadImage(File.ReadAllBytes(loadPath), markTextureNonReadable))
				{
					UnityEngine.Debug.LogWarning("Couldn't load image at path: " + loadPath);
					UnityEngine.Object.DestroyImmediate(result);
					return null;
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
				UnityEngine.Object.DestroyImmediate(result);
				return null;
			}
			finally
			{
				if (loadPath != imagePath)
				{
					try
					{
						File.Delete(loadPath);
					}
					catch
					{
					}
				}
			}
		}
		return result;
	}

	public static Texture2D GetVideoThumbnail(string videoPath, int maxSize = -1, double captureTimeInSeconds = -1.0, bool markTextureNonReadable = true, bool generateMipmaps = true, bool linearColorSpace = false)
	{
		if (maxSize <= 0)
		{
			maxSize = SystemInfo.maxTextureSize;
		}
		string text = AJC.CallStatic<string>("GetVideoThumbnail", new object[6]
		{
			Context,
			videoPath,
			TemporaryImagePath + ".png",
			false,
			maxSize,
			captureTimeInSeconds
		});
		if (!string.IsNullOrEmpty(text))
		{
			return LoadImageAtPath(text, maxSize, markTextureNonReadable, generateMipmaps, linearColorSpace);
		}
		return null;
	}

	public static async Task<Texture2D> GetVideoThumbnailAsync(string videoPath, int maxSize = -1, double captureTimeInSeconds = -1.0, bool markTextureNonReadable = true)
	{
		if (maxSize <= 0)
		{
			maxSize = SystemInfo.maxTextureSize;
		}
		string temporaryImagePath = TemporaryImagePath;
		string text = await TryCallNativeAndroidFunctionOnSeparateThread(() => AJC.CallStatic<string>("GetVideoThumbnail", new object[6]
		{
			Context,
			videoPath,
			temporaryImagePath + ".png",
			false,
			maxSize,
			captureTimeInSeconds
		}));
		if (!string.IsNullOrEmpty(text))
		{
			return await LoadImageAtPathAsync(text, maxSize, markTextureNonReadable);
		}
		return null;
	}

	public static ImageProperties GetImageProperties(string imagePath)
	{
		if (!File.Exists(imagePath))
		{
			throw new FileNotFoundException("File not found at " + imagePath);
		}
		string text = AJC.CallStatic<string>("GetImageProperties", new object[2] { Context, imagePath });
		int result = 0;
		int result2 = 0;
		string text2 = null;
		ImageOrientation orientation = ImageOrientation.Unknown;
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split('>');
			if (array != null && array.Length >= 4)
			{
				if (!int.TryParse(array[0].Trim(), out result))
				{
					result = 0;
				}
				if (!int.TryParse(array[1].Trim(), out result2))
				{
					result2 = 0;
				}
				text2 = array[2].Trim();
				if (text2.Length == 0)
				{
					switch (Path.GetExtension(imagePath).ToLowerInvariant())
					{
					case ".png":
						text2 = "image/png";
						break;
					case ".jpg":
					case ".jpeg":
						text2 = "image/jpeg";
						break;
					case ".gif":
						text2 = "image/gif";
						break;
					case ".bmp":
						text2 = "image/bmp";
						break;
					default:
						text2 = null;
						break;
					}
				}
				if (int.TryParse(array[3].Trim(), out var result3))
				{
					orientation = (ImageOrientation)result3;
				}
			}
		}
		return new ImageProperties(result, result2, text2, orientation);
	}

	public static VideoProperties GetVideoProperties(string videoPath)
	{
		if (!File.Exists(videoPath))
		{
			throw new FileNotFoundException("File not found at " + videoPath);
		}
		string text = AJC.CallStatic<string>("GetVideoProperties", new object[2] { Context, videoPath });
		int result = 0;
		int result2 = 0;
		long result3 = 0L;
		float result4 = 0f;
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split('>');
			if (array != null && array.Length >= 4)
			{
				if (!int.TryParse(array[0].Trim(), out result))
				{
					result = 0;
				}
				if (!int.TryParse(array[1].Trim(), out result2))
				{
					result2 = 0;
				}
				if (!long.TryParse(array[2].Trim(), out result3))
				{
					result3 = 0L;
				}
				if (!float.TryParse(array[3].Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out result4))
				{
					result4 = 0f;
				}
			}
		}
		if (result4 == -90f)
		{
			result4 = 270f;
		}
		return new VideoProperties(result, result2, result3, result4);
	}
}
