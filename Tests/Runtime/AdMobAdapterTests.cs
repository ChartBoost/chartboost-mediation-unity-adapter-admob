using System;
using System.Collections.Generic;
using Chartboost.Mediation.AdMob;
using Chartboost.Testing;
using NUnit.Framework;

namespace Chartboost.Tests
{
    internal class AdMobAdapterTests
    {
        [Test]
        public void Identity() => AdapterContract.AssertIdentity("admob", "AdMob", AdMobAdapter.AdapterUnityVersion,
            AdMobAdapter.PartnerIdentifier, AdMobAdapter.PartnerDisplayName, AdMobAdapter.AdapterNativeVersion, AdMobAdapter.PartnerSDKVersion);

        [Test]
        public void TestDeviceIdsKeepsItsValue()
            => AdapterContract.AssertKeeps<IReadOnlyCollection<string>>(() => AdMobAdapter.TestDeviceIds, value => AdMobAdapter.TestDeviceIds = value,
                new[] { "33BE2250B43518CCDA7DE426D04EE231", "33BE2250B43518CCDA7DE426D04EE232" }, Array.Empty<string>());

        [Test]
        public void TestDeviceIdsReadsEmptyAfterNull()
            => AdapterContract.AssertNullReadsEmpty(() => AdMobAdapter.TestDeviceIds, value => AdMobAdapter.TestDeviceIds = value);
    }
}
