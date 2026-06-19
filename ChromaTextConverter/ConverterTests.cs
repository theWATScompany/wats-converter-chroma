using System;
using System.Collections.Generic;
using Virinco.WATS.Testing;
using Virinco.WATS.Interface;
using Virinco.WATS.Converter.Chroma;
using Xunit;

namespace ChromaTextConverter.Tests
{
    public class ChromaTextConverterTests : TextConverterTestBase
    {
        protected override IReportConverter_v2 CreateConverter()
        {
            var args = new ChromaTextConverter().ConverterParameters;
            args["operationTypeCode"] = "10";
            return new ChromaTextConverter(args);
        }

        [Fact]
        public void ConvertOnly() => RunConvertOnly(@"Data\AZMM2A184427#-10-57-23-June-2022.txt");

        [Fact]
        public void ConvertAndValidate() => RunConvertAndValidate(@"Data\AZMM2A184427#-10-57-23-June-2022.txt");

        [Fact]
        public void ConvertAndSimulate() => RunConvertAndSimulate(@"Data\AZMM2A184427#-10-57-23-June-2022.txt");

        [Fact]
        public void ConvertAndUpload() => RunConvertAndUpload(@"Data\AZMM2A184427#-10-57-23-June-2022.txt");
    }
}
