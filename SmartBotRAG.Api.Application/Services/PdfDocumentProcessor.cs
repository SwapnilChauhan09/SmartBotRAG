using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;

namespace SmartBotRAG.Api.Application.Services
{
    public class PdfDocumentProcessor : IDocumentProcessor
    {
        public async Task<IEnumerable<(string id, string text)>> ExtractChunksAsync(Stream documentStream, string fileName)
        {
            using var ms = new MemoryStream();
            await documentStream.CopyToAsync(ms);
            ms.Seek(0, SeekOrigin.Begin);

            var texts = new List<(string id, string text)>();

            using (var doc = PdfDocument.Open(ms))
            {
                int pageNo = 0;
                foreach (var page in doc.GetPages())
                {
                    pageNo++;
                    var txt = page.Text;
                    if (string.IsNullOrWhiteSpace(txt)) continue;
                    texts.Add(($"{fileName}_page_{pageNo}", txt));
                }
            }

            return texts;
        }
    }
}
