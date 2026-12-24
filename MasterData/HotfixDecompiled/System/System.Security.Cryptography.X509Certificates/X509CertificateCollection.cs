namespace System.Security.Cryptography.X509Certificates
{
	[Serializable]
	public class X509CertificateCollection : CollectionBase
	{
		public class X509CertificateEnumerator : IEnumerator
		{
			private IEnumerator enumerator;

			public X509Certificate Current => (X509Certificate)enumerator.Current;

			object IEnumerator.Current => enumerator.Current;

			public X509CertificateEnumerator(X509CertificateCollection mappings)
			{
				enumerator = ((IEnumerable)mappings).GetEnumerator();
			}

			bool IEnumerator.MoveNext()
			{
				return enumerator.MoveNext();
			}

			void IEnumerator.Reset()
			{
				enumerator.Reset();
			}

			public bool MoveNext()
			{
				return enumerator.MoveNext();
			}
		}

		public X509Certificate this[int index] => (X509Certificate)InnerList[index];

		public X509CertificateCollection()
		{
		}

		public X509CertificateCollection(X509CertificateCollection value)
		{
			AddRange(value);
		}

		public void AddRange(X509CertificateCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.InnerList.Count; i++)
			{
				InnerList.Add(value[i]);
			}
		}

		public new X509CertificateEnumerator GetEnumerator()
		{
			return new X509CertificateEnumerator(this);
		}

		public override int GetHashCode()
		{
			return InnerList.GetHashCode();
		}
	}
}
