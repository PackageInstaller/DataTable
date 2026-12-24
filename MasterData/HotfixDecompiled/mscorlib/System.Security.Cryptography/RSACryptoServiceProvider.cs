namespace System.Security.Cryptography
{
	[ComVisible(true)]
	public sealed class RSACryptoServiceProvider : RSA
	{
		private static volatile CspProviderFlags s_UseMachineKeyStore;

		private KeyPairPersistence store;

		private bool persistKey;

		private bool persisted;

		private bool privateKeyExportable = true;

		private bool m_disposed;

		private RSAManaged rsa;

		public static bool UseMachineKeyStore => s_UseMachineKeyStore == CspProviderFlags.UseMachineKeyStore;

		public override int KeySize
		{
			get
			{
				if (rsa == null)
				{
					return KeySizeValue;
				}
				return rsa.KeySize;
			}
		}

		[ComVisible(false)]
		public bool PublicOnly => rsa.PublicOnly;

		public RSACryptoServiceProvider()
			: this(1024)
		{
		}

		public RSACryptoServiceProvider(CspParameters parameters)
			: this(1024, parameters)
		{
		}

		public RSACryptoServiceProvider(int dwKeySize)
		{
			Common(dwKeySize, parameters: false);
		}

		public RSACryptoServiceProvider(int dwKeySize, CspParameters parameters)
		{
			bool flag = parameters != null;
			Common(dwKeySize, flag);
			if (flag)
			{
				Common(parameters);
			}
		}

		private void Common(int dwKeySize, bool parameters)
		{
			LegalKeySizesValue = new KeySizes[1];
			LegalKeySizesValue[0] = new KeySizes(384, 16384, 8);
			base.KeySize = dwKeySize;
			rsa = new RSAManaged(KeySize);
			rsa.KeyGenerated += OnKeyGenerated;
			persistKey = parameters;
			if (!parameters)
			{
				CspParameters cspParameters = new CspParameters(1);
				if (UseMachineKeyStore)
				{
					cspParameters.Flags |= CspProviderFlags.UseMachineKeyStore;
				}
				store = new KeyPairPersistence(cspParameters);
			}
		}

		private void Common(CspParameters p)
		{
			store = new KeyPairPersistence(p);
			bool flag = store.Load();
			bool flag2 = (p.Flags & CspProviderFlags.UseExistingKey) != 0;
			privateKeyExportable = (p.Flags & CspProviderFlags.UseNonExportableKey) == 0;
			if (flag2 && !flag)
			{
				throw new CryptographicException("Keyset does not exist");
			}
			if (store.KeyValue != null)
			{
				persisted = true;
				FromXmlString(store.KeyValue);
			}
		}

		~RSACryptoServiceProvider()
		{
			Dispose(disposing: false);
		}

		public override byte[] EncryptValue(byte[] rgb)
		{
			return rsa.EncryptValue(rgb);
		}

		public override RSAParameters ExportParameters(bool includePrivateParameters)
		{
			if (includePrivateParameters && !privateKeyExportable)
			{
				throw new CryptographicException("cannot export private key");
			}
			RSAParameters result = rsa.ExportParameters(includePrivateParameters);
			if (includePrivateParameters)
			{
				if (result.D == null)
				{
					throw new ArgumentNullException("Missing D parameter for the private key.");
				}
				if (result.P == null || result.Q == null || result.DP == null || result.DQ == null || result.InverseQ == null)
				{
					throw new CryptographicException("Missing some CRT parameters for the private key.");
				}
			}
			return result;
		}

		public override void ImportParameters(RSAParameters parameters)
		{
			rsa.ImportParameters(parameters);
		}

		private HashAlgorithm GetHash(object halg)
		{
			if (halg == null)
			{
				throw new ArgumentNullException("halg");
			}
			HashAlgorithm hashAlgorithm = null;
			if (halg is string)
			{
				hashAlgorithm = GetHashFromString((string)halg);
			}
			else if (halg is HashAlgorithm)
			{
				hashAlgorithm = (HashAlgorithm)halg;
			}
			else
			{
				if (!(halg is Type))
				{
					throw new ArgumentException("halg");
				}
				hashAlgorithm = (HashAlgorithm)Activator.CreateInstance((Type)halg);
			}
			if (hashAlgorithm == null)
			{
				throw new ArgumentException("Could not find provider for halg='" + halg?.ToString() + "'.", "halg");
			}
			return hashAlgorithm;
		}

		private HashAlgorithm GetHashFromString(string name)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create(name);
			if (hashAlgorithm != null)
			{
				return hashAlgorithm;
			}
			try
			{
				return HashAlgorithm.Create(GetHashNameFromOID(name));
			}
			catch (CryptographicException ex)
			{
				throw new ArgumentException(ex.Message, "halg", ex);
			}
		}

		private string GetHashNameFromOID(string oid)
		{
			return oid switch
			{
				"1.3.14.3.2.26" => "SHA1", 
				"1.2.840.113549.2.5" => "MD5", 
				"2.16.840.1.101.3.4.2.1" => "SHA256", 
				"2.16.840.1.101.3.4.2.2" => "SHA384", 
				"2.16.840.1.101.3.4.2.3" => "SHA512", 
				_ => throw new CryptographicException(oid + " is an unsupported hash algorithm for RSA signing"), 
			};
		}

		public bool VerifyData(byte[] buffer, object halg, byte[] signature)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (signature == null)
			{
				throw new ArgumentNullException("signature");
			}
			HashAlgorithm hash = GetHash(halg);
			byte[] hashValue = hash.ComputeHash(buffer);
			return PKCS1.Verify_v15(this, hash, hashValue, signature);
		}

		public bool VerifyHash(byte[] rgbHash, string str, byte[] rgbSignature)
		{
			if (rgbHash == null)
			{
				throw new ArgumentNullException("rgbHash");
			}
			if (rgbSignature == null)
			{
				throw new ArgumentNullException("rgbSignature");
			}
			HashAlgorithm hash = HashAlgorithm.Create((str == null) ? "SHA1" : GetHashNameFromOID(str));
			return PKCS1.Verify_v15(this, hash, rgbHash, rgbSignature);
		}

		protected override void Dispose(bool disposing)
		{
			if (!m_disposed)
			{
				if (persisted && !persistKey)
				{
					store.Remove();
				}
				if (rsa != null)
				{
					rsa.Clear();
				}
				m_disposed = true;
			}
		}

		private void OnKeyGenerated(object sender, EventArgs e)
		{
			if (persistKey && !persisted)
			{
				store.KeyValue = ToXmlString(!rsa.PublicOnly);
				store.Save();
				persisted = true;
			}
		}

		[ComVisible(false)]
		public void ImportCspBlob(byte[] keyBlob)
		{
			if (keyBlob == null)
			{
				throw new ArgumentNullException("keyBlob");
			}
			RSA rSA = CryptoConvert.FromCapiKeyBlob(keyBlob);
			if (rSA is RSACryptoServiceProvider)
			{
				RSAParameters parameters = rSA.ExportParameters(!(rSA as RSACryptoServiceProvider).PublicOnly);
				ImportParameters(parameters);
			}
			else
			{
				try
				{
					RSAParameters parameters2 = rSA.ExportParameters(includePrivateParameters: true);
					ImportParameters(parameters2);
				}
				catch
				{
					RSAParameters parameters3 = rSA.ExportParameters(includePrivateParameters: false);
					ImportParameters(parameters3);
				}
			}
			CspParameters cspParameters = new CspParameters(1);
			cspParameters.KeyNumber = ((keyBlob[5] != 36) ? 1 : 2);
			if (UseMachineKeyStore)
			{
				cspParameters.Flags |= CspProviderFlags.UseMachineKeyStore;
			}
			store = new KeyPairPersistence(cspParameters);
		}
	}
}
