using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft_Agent_Framework
{
    public class RawLoggingHandler : DelegatingHandler
    {
        public RawLoggingHandler() : base(new HttpClientHandler()) { }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Content is not null)
            {
                var reqBody = await request.Content.ReadAsStringAsync(cancellationToken);
                Console.WriteLine("=== REQUEST BODY ===\n" + reqBody);
            }

            var response = await base.SendAsync(request, cancellationToken);

            var respBody = await response.Content.ReadAsStringAsync(cancellationToken);
            Console.WriteLine("=== RESPONSE STATUS: " + response.StatusCode + " ===");
            Console.WriteLine("=== RESPONSE BODY ===\n" + respBody);

            // Content was consumed above — give the caller a fresh stream
            response.Content = new StringContent(respBody, System.Text.Encoding.UTF8, "application/json");
            return response;
        }
    }
}
